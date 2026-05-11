namespace My_Resturant.DTOs.Resevation
{
    public class MissedReservationPredictionDTO
    {
        public int reservationId { get; set; }
        public string customerName { get; set; }
        public int riskPercentage { get; set; }
        public string reason { get; set; }
        public string recommendation { get; set; }
    }
}
