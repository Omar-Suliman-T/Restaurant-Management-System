using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using System.Net.Http.Headers;
using System.Text.Json;

namespace My_Resturant.Implementations.AiServices
{
    public class PricingAIService
    {
        private readonly RestDbContext _context;
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public PricingAIService(
            RestDbContext context,
            HttpClient http,
            IConfiguration config)
        {
            _context = context;
            _http = http;
            _config = config;
        }

        public async Task<List<string>> SuggestPricing()
        {
            var items = await _context.Items
                .Include(i => i.itemIngrediantDetails)
                    .ThenInclude(ii => ii.Ingrediant)
                .ToListAsync();

            var itemCosts = items.Select(item =>
            {
                var cost = item.itemIngrediantDetails.Sum(ii =>
                    ii.quantityRequired * ii.Ingrediant.costPerUnit
                );

                return new
                {
                    Name = item.name,
                    Cost = cost
                };
            }).ToList();

            var meals = await _context.Meals
                .Include(m => m.mealItemDetails)
                    .ThenInclude(md => md.Item)
                        .ThenInclude(i => i.itemIngrediantDetails)
                            .ThenInclude(ii => ii.Ingrediant)
                .ToListAsync();

            var mealCosts = meals.Select(meal =>
            {
                decimal totalCost = 0;

                foreach (var mealItem in meal.mealItemDetails)
                {
                    var itemCost = mealItem.Item.itemIngrediantDetails.Sum(ii =>
                        ii.quantityRequired * ii.Ingrediant.costPerUnit
                    );

                    totalCost += itemCost * mealItem.quantity;
                }

                return new
                {
                    Name = meal.name,
                    Cost = totalCost
                };
            }).ToList();

            var itemsText = string.Join("\n", itemCosts.Select(i => $"{i.Name}: cost = {i.Cost}"));
            var mealsText = string.Join("\n", mealCosts.Select(m => $"{m.Name}: cost = {m.Cost}"));

            var prompt = $@"
                You are an AI pricing expert for a restaurant.

                Based on the following cost data:

                ITEMS:
                {itemsText}

                MEALS:
                {mealsText}

                Suggest selling prices.

                IMPORTANT:
                - Include profit margin (30% to 70%)
                - Keep prices realistic
                - Return ONLY plain text
                - Each result must be on its own line
                - END each line STRICTLY with ## (no spaces after)

                Example:
                Burger: 8.5##
                Pizza: 10##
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

            var outputText =
                doc.RootElement
                   .GetProperty("output")[0]
                   .GetProperty("content")[0]
                   .GetProperty("text")
                   .GetString();

            if (string.IsNullOrWhiteSpace(outputText))
                return new List<string>();

            var suggestions = outputText
                .Split("##", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return suggestions;
        }
    }
}