namespace Cookbook.Web.ViewModels.PlannedMeal
{
    public class PlannedMealDayViewModel
    {
        public string Date { get; set; } = null!;

        public IReadOnlyList<PlannedMealViewModel> Meals { get; set; }
            = Array.Empty<PlannedMealViewModel>();
    }
}
