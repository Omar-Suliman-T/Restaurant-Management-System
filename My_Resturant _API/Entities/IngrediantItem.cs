namespace My_Resturant.Entities
{
    public class IngrediantItem : MainEntity
    {

        public int IngrediantId { get; set; }
        public Ingrediant Ingrediant { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public decimal quantityRequired { get; set; }

    }
}
