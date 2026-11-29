namespace Cookbook.Web.ViewModels.PlannedMeal
{
    public class PlannedMealViewModel
    {
        public int Id { get; set; }

        public int RecipeId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string CategoryName { get; set; } = string.Empty;
    }
}
