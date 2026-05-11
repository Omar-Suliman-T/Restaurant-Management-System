namespace My_Resturant.DTOs.Resevation
{
    public class MissedReservationPredictionAIResultDTO
    {
        public int RiskPercentage { get; set; }
        public string Reason { get; set; }
        public string Recommendation { get; set; }
    }
}
