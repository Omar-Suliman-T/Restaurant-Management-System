namespace My_Resturant.Entities
{
    public class mealDetials:MainEntity
    {
        public int itemID { get; set; }
        public int quantity { get; set; }
        public int mealID { get; set; }
        public virtual Item Item { get; set; }
        public virtual Meal Meal { get; set; }
    }
}
