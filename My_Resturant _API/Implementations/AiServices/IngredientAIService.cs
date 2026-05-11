using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using System.Net.Http.Headers;
using System.Text.Json;

namespace My_Resturant.Implementations.AiServices
{
    public class IngredientAIService
    {
        private readonly RestDbContext _context;
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public IngredientAIService(
            RestDbContext context,
            HttpClient http,
            IConfiguration config)
        {
            _context = context;
            _http = http;
            _config = config;
        }

        public async Task<List<string>> SuggestDishesFromExpiringIngredients()
        {
            var ingredients = await _context.ingrediants
                .Where(i => i.expiryDate <= DateTime.Today.AddDays(3))
                .Select(i => i.name)
                .ToListAsync();

            if (!ingredients.Any())
                return new List<string>();

            var ingredientList = string.Join(", ", ingredients);

            var prompt = $@"
                These ingredients will expire soon in a restaurant:

                {ingredientList}

                Suggest dishes that can be made using these ingredients to reduce food waste.

                IMPORTANT:
                - Give one suggestion per ingredient.
                - End EACH suggestion with ###
                - Do NOT add anything else.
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
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine(error);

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
                .Split("###", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            return suggestions;
        }
    }
}