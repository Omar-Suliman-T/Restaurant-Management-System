namespace My_Resturant.DTOs.ItemIngrediantDTOs
{
    public class GetItemIngrediantDTOs
    {
        public int ingrediantId { get; set; }
        public string ingrediantName { get; set; }
        public decimal requiredQuanttiy { get; set; }
        public decimal availableQuantity { get; set; }
        public DateTime expiryDate { get; set; }
    }
}
