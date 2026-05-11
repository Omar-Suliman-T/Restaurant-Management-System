namespace My_Resturant.Entities
{
    public class Ingrediant : MainEntity
    {
        public string name { get; set; }
        public int? unit { get; set; }
        public string? image { get; set; }
        public DateTime expiryDate { get; set; }
        public decimal costPerUnit { get; set; }
        public decimal availableQuantity {get; set;}
        public ICollection<IngrediantItem> IngrediantItemDetails { get; set; }

        //public ICollection<IngrediantMeal> IngrediantMealDetails { get; set; }
    }

}

