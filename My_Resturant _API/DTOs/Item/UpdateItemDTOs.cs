using My_Resturant.DTOs.ItemIngrediantDTOs;

namespace My_Resturant.DTOs.Item
{
    public class UpdateItemDTOs
    {
        public string? name { get; set; }
        public string? description { get; set; }
        public double? price { get; set; }
        public string? category { get; set; }
        public IFormFile?image { get; set; }
        public int? stock { get; set; }
        public bool?isActive { get; set; }
        public List<CreateOrUpdateItemIngredinatDTOs> ingrediantList { get; set; } 
    }
}
