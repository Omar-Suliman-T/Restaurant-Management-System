using Microsoft.EntityFrameworkCore;
using My_Resturant.Context;
using My_Resturant.DTOs.Resevation;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;

namespace My_Resturant.Implementations.AiServices
{
    public class ReservationAIService
    {
        private readonly RestDbContext _context;
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public ReservationAIService(
            RestDbContext context,
            HttpClient http,
            IConfiguration config)
        {
            _context = context;
            _http = http;
            _config = config;
        }

        public async Task<List<MissedReservationPredictionDTO>> PredictUpcomingReservations()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var limitDate = today.AddDays(2);

            var reservations = await _context.Reservations
                .Where(r => r.ReservationDate >= today &&
                            r.ReservationDate <= limitDate)
                .ToListAsync();

            var results = new List<MissedReservationPredictionDTO>();

            foreach (var reservation in reservations)
            {

                var person = await _context.People
                    .Where(p => p.id == reservation.Personid)
                    .FirstOrDefaultAsync();

                var history = await (
                    from r in _context.Reservations
                    join l in _context.LookupItems
                        on r.status equals l.id into statusJoin
                    from status in statusJoin.DefaultIfEmpty()
                    where r.Personid == reservation.Personid
                    orderby r.ReservationDate descending
                    select new
                    {
                        r.ReservationDate,
                        r.reservationTime,
                        r.numberOfPeople,
                        StatusName = status != null ? status.name : "Unknown"
                    }
                )
                .Take(5)
                .ToListAsync();

                var historyText = history.Any()
                    ? string.Join(", ", history.Select(h =>
                        $"{h.ReservationDate} {h.reservationTime} ({h.numberOfPeople} ppl) - Status: {h.StatusName}"))
                    : "No history";

                var prompt = $@"
                    You are an AI system predicting no-show risk in a restaurant.

                    Reservation:
                    - Name: {person?.firstName} {person?.lastName}
                    - Date: {reservation.ReservationDate}
                    - Time: {reservation.reservationTime}
                    - People: {reservation.numberOfPeople}

                    History:
                    {historyText}

                    IMPORTANT:
                    Return ONLY valid JSON.

                    Format:
                    {{
                      ""RiskPercentage"": 0-100,
                      ""Reason"": ""short reason"",
                      ""Recommendation"": ""CONFIRM | REMIND | LOW_RISK""
                    }}
                    ";

                var body = new
                {
                    model = "gpt-4.1-mini",
                    input = prompt,
                    text = new
                    {
                        format = new
                        {
                            type = "json_object"
                        }
                    }
                };

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.openai.com/v1/responses");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

                request.Content = JsonContent.Create(body);

                var response = await _http.SendAsync(request);

                var rawResult = await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();

                MissedReservationPredictionAIResultDTO aiData;

                try
                {
                    using var doc = JsonDocument.Parse(rawResult);

                    var text =
                        doc.RootElement
                           .GetProperty("output")[0]
                           .GetProperty("content")[0]
                           .GetProperty("text")
                           .GetString();

                    Debug.WriteLine("===== AI RESPONSE =====");
                    Debug.WriteLine(text);

                    aiData = JsonSerializer.Deserialize<MissedReservationPredictionAIResultDTO>(
                        text,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new MissedReservationPredictionAIResultDTO();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex.Message);

                    aiData = new MissedReservationPredictionAIResultDTO
                    {
                        RiskPercentage = 0,
                        Reason = "AI parsing failed",
                        Recommendation = "UNKNOWN"
                    };
                }

                results.Add(new MissedReservationPredictionDTO
                {
                    reservationId = reservation.id,
                    customerName = person?.firstName + " " + person?.lastName,
                    riskPercentage = aiData.RiskPercentage,
                    reason = aiData.Reason,
                    recommendation = aiData.Recommendation
                });
            }

            return results;
        }
    }
}