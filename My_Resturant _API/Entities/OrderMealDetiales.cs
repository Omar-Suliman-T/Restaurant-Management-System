namespace My_Resturant.Entities
{
    public class OrderMealDetiales : MainEntity
    {
        public int orderId { get; set; }
        public int mealId { get; set; }
        public int quantity { get; set; }
        public virtual Order Order { get; set; }
        public virtual Meal Meal { get; set; }
    }
}
