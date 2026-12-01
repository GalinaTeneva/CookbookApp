namespace Cookbook.Services.Data.PlannedMeal.Request
{
    public class MealPlanEntryRequestData
    {
        public string UserId { get; set; } = null!;

        public int RecipeId { get; set; }

        public DateOnly PlannedDate { get; set; }
    }
}
