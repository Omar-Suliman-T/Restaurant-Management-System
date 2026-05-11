namespace My_Resturant.Entities
{
    public class Order : MainEntity
    {
        public int personId { get; set; }
        public int orderStatus { get; set; }
        public string deliveryAdress { get; set; }
        public string? costumerNotes { get; set; }
        public int? rating { get; set; }
        public double netPrice { get; set; }
        public string? discountCode { get; set; }

        public ICollection<OrderItemDetails> OrderItemDetails { get; set; } = new List<OrderItemDetails>();
        public ICollection<OrderMealDetiales> OrderMealDetiales { get; set; } = new List<OrderMealDetiales>();
        public ICollection<EmailLog> EmailLogs { get; set; } = new List<EmailLog>();
    }
}