namespace Cookbook.Web.ViewModels.PlannedMeal
{
    public class PlannedMealDayViewModel
    {
        public DateOnly Date { get; set; }

        public IReadOnlyList<PlannedMealViewModel> Meals { get; set; }
            = Array.Empty<PlannedMealViewModel>();
    }
}
