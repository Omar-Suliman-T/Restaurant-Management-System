namespace My_Resturant.DTOs.MealItemDTOs
{
    public class CreateOrUpdateMealItemDTOs
    {
        // the mealid sent to the controller 
        public int itemId { get; set; }
        public int quantity { get; set; } //the number of added or deleted items
    }
}
