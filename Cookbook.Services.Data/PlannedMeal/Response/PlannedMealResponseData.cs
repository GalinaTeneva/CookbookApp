using Cookbook.Services.Data.Recipe.Response;

namespace Cookbook.Services.Data.PlannedMeal.Response
{
    public class PlannedMealResponseData
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public string CreatedBy { get; set; } = null!;

        public DateOnly PlannedDate { get; set; }
        public RecipeShortDetailsResponseData Recipe { get; set; } = null!;

    }
}
