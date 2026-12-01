using System.ComponentModel.DataAnnotations;

using static Cookbook.Common.ErrorMessages.PlannedMeal;

namespace Cookbook.Web.ViewModels.PlannedMeal
{
    public class PlannedMealInputModel
    {
        [Required(ErrorMessage = RecipeIdRequiredMessage)]
        public int RecipeId { get; set; }

        [Required(ErrorMessage = PlannedDateRequiredMessage)]
        public DateOnly PlannedDate { get; set; }
    }
}
