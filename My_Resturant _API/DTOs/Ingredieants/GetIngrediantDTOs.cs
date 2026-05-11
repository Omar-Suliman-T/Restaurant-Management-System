using My_Resturant.Entities;

namespace My_Resturant.DTOs.Ingredieants
{
    public class GetIngrediantDTOs
    {
        public int id { get; set; }
        public string name { get; set; }
        public string unit { get; set; }
        public string? image { get; set; }
        public bool isActive { get; set; }
        public DateTime creationDate { get; set; }
        public DateTime? modificationDate { get; set; }
        public DateTime expiryDate { get; set; }
        public decimal availableQuantity { get; set; }
        public decimal costPerUnit {  get; set; }
    }
}
