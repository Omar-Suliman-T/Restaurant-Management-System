namespace My_Resturant.Entities
{
    public class EmailLog
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public string EmailType { get; set; }
        public DateTime SentAt { get; set; }
        public string? RecommendedItems { get; set; }
        public string? Message { get; set; }

        public Person Customer { get; set; } 
        public Order Order { get; set; }
    }
}
