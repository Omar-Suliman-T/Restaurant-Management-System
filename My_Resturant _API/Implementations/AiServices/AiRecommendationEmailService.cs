using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using My_Resturant.Entities;
using My_Resturant.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace My_Resturant.Implementations.AiServices
{
    public class AiRecommendationEmailService
    {
        private readonly RestDbContext _context;
        private readonly IEmailService _emailService;
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public AiRecommendationEmailService(
            RestDbContext context,
            IEmailService emailService,
            HttpClient http,
            IConfiguration config)
        {
            _context = context;
            _emailService = emailService;
            _http = http;
            _config = config;
        }

        public async Task SendRecommendations()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItemDetails)
                .Include(o => o.OrderMealDetiales)
                .OrderByDescending(o => o.creationDate)
                .Take(1)
                .ToListAsync();

            foreach (var order in orders)
            {
                var customer = await _context.People
                    .FirstOrDefaultAsync(p => p.id == order.personId);

                if (customer == null) continue;

                var itemIds = order.OrderItemDetails.Select(x => x.itemId).ToList();
                var mealIds = order.OrderMealDetiales.Select(x => x.mealId).ToList();

                var items = await _context.Items
                    .Where(i => itemIds.Contains(i.id))
                    .ToListAsync();

                var meals = await _context.Meals
                    .Where(m => mealIds.Contains(m.id))
                    .ToListAsync();

                var categoryId =
                    items.FirstOrDefault()?.categoryId ??
                    meals.FirstOrDefault()?.categoryId ??
                    0;

                var sameCategoryItems = await _context.Items
                    .Where(i => i.categoryId == categoryId)
                    .ToListAsync();

                var sameCategoryMeals = await _context.Meals
                    .Where(m => m.categoryId == categoryId)
                    .ToListAsync();

                var prompt = $@"
                    Customer ordered items: {string.Join(", ", items.Select(i => i.name))}
                    Customer ordered meals: {string.Join(", ", meals.Select(m => m.name))}

                    Suggest ONE item or meal from this list:

                    Items: {string.Join(", ", sameCategoryItems.Select(i => i.name))}
                    Meals: {string.Join(", ", sameCategoryMeals.Select(m => m.name))}

                    IMPORTANT:
                    - Return ONLY one name
                    - No explanation
                    ";

                var body = new
                {
                    model = "gpt-4.1-mini",
                    input = prompt
                };

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.openai.com/v1/responses");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

                request.Content = JsonContent.Create(body);

                var response = await _http.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);

                string? recommendedName = null;

                try
                {
                    recommendedName = doc.RootElement
                        .GetProperty("output")
                        .EnumerateArray()
                        .First()
                        .GetProperty("content")
                        .EnumerateArray()
                        .First()
                        .GetProperty("text")
                        .GetString()
                        ?.Trim();
                }
                catch
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(recommendedName))
                    continue;

                var item = await _context.Items
                    .FirstOrDefaultAsync(i => i.name == recommendedName);

                var meal = await _context.Meals
                    .FirstOrDefaultAsync(m => m.name == recommendedName);

                string imageHtml = "";

                if (item != null && !string.IsNullOrEmpty(item.image))
                {
                    imageHtml = $"<img src='{item.image}' style='width:250px;border-radius:10px;margin-top:10px;' />";
                }
                else if (meal != null && !string.IsNullOrEmpty(meal.image))
                {
                    imageHtml = $"<img src='{meal.image}' style='width:250px;border-radius:10px;margin-top:10px;' />";
                }

                var messageText = $@"
                    <h2>Hello {customer.firstName},</h2>
                    <p>We recommend: <b>{recommendedName}</b></p>
                    {imageHtml}
                    <p>Try it now 🍽️</p>
                ";

                await _emailService.SendEmailAsync(
                    customer.email,
                    "We think you'll love this 🍽️",
                    messageText
                );

                _context.EmailLogs.Add(new EmailLog
                {
                    CustomerId = customer.id,
                    OrderId = order.id,
                    EmailType = "Recommendation",
                    SentAt = DateTime.Now,
                    RecommendedItems = recommendedName,
                    Message = messageText
                });

                await _context.SaveChangesAsync();
            }
        }
    }
}