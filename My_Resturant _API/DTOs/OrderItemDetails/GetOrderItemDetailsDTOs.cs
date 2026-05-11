namespace My_Resturant.DTOs.OrderDetails
{
    public class GetOrderItemDetailsDTOs
    {
        public int itemId { get; set; }
        public string name { get; set; }
        public int quantity { get; set; }
        public string? image { get; set; }
    }
}
