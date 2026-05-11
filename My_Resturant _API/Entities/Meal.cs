namespace My_Resturant.Entities
{
    public class Meal:MainEntity
    {
        public string name { get; set; }
        public string description { get; set; }
        public string? image {  get; set; }
        public int? categoryId { get; set; }
        public double price { get; set; }
        public int stock { get; set; }
        //public ICollection<IngrediantMeal> mealIngrediantDetails { get; set; }
        public ICollection<mealDetials> mealItemDetails { get; set; }
    }
}
