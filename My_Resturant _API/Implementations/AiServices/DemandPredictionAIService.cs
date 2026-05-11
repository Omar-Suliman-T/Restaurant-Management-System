using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using System.Net.Http.Headers;
using System.Text.Json;

namespace My_Resturant.Implementations.AiServices
{
    public class DemandPredictionAIService
    {
        private readonly RestDbContext _context;
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public DemandPredictionAIService(
            RestDbContext context,
            HttpClient http,
            IConfiguration config)
        {
            _context = context;
            _http = http;
            _config = config;
        }

        public async Task<List<string>> PredictTomorrowDemand()
        {
            var lastWeek = DateTime.Today.AddDays(-7);

            var itemStats = await _context.OrderItemDetails
                .Where(o => o.creationDate >= lastWeek)
                .GroupBy(o => o.itemId)
                .Select(g => new
                {
                    ItemId = g.Key,
                    TotalQuantity = g.Sum(x => x.quantity)
                })
                .Join(_context.Items,
                    g => g.ItemId,
                    i => i.id,
                    (g, i) => new
                    {
                        Name = i.name,
                        Quantity = g.TotalQuantity
                    })
                .ToListAsync();

            var mealStats = await _context.OrderMealDetails
                .Where(o => o.creationDate >= lastWeek)
                .GroupBy(o => o.mealId)
                .Select(g => new
                {
                    MealId = g.Key,
                    TotalQuantity = g.Sum(x => x.quantity)
                })
                .Join(_context.Meals,
                    g => g.MealId,
                    m => m.id,
                    (g, m) => new
                    {
                        Name = m.name,
                        Quantity = g.TotalQuantity
                    })
                .ToListAsync();

            var itemsText = string.Join("\n", itemStats.Select(i => $"{i.Name}: {i.Quantity}"));
            var mealsText = string.Join("\n", mealStats.Select(m => $"{m.Name}: {m.Quantity}"));

            var prompt = $@"
                You are an AI system helping a restaurant.

                Based on last week's sales data:

                ITEMS:
                {itemsText}

                MEALS:
                {mealsText}

                Predict how many units should be prepared tomorrow.

                IMPORTANT:
                - Each result must be on a new line
                - Format: Name: Quantity (short reason)
                - END each line with ##
                - No extra text

                Example:
                Burger: 20 (high demand)##
                Pizza: 15 (stable)##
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

            var result = outputText
                .Split("##", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return result;
        }
    }
}