namespace My_Resturant.DTOs.Ingredieants
{
    public class AddIngrediantsDTOs
    {
        public string name { get; set; }
        public string unit { get; set; }
        public IFormFile? image { get; set; }
        public DateTime expiryDate { get; set; }
        public decimal availableQuantity { get; set; }
        public bool isActive { get; set; }
        public decimal costPerUnit { get; set; }
    }
}
