namespace My_Resturant.Entities
{
    public class Item : MainEntity
    {
        public string name {  get; set; }
        public string description { get; set; }
        public double price { get; set; }
        public int? categoryId { get; set; }
        public string? image { get; set; }
        public int stock { get; set; }
        public ICollection<IngrediantItem> itemIngrediantDetails { get; set; }
        public ICollection<mealDetials> itemMealDetails { get; set; }
    }
}
