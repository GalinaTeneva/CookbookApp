using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.PlannedMeal.Response;
using Cookbook.Web.ViewModels.PlannedMeal;
using Microsoft.AspNetCore.Mvc;

using static Cookbook.Common.ApplicationConstants;

namespace Cookbook.Controllers
{
    public class PlansController : BaseController
    {
        private readonly IPlannedMealService plannedMealService;

        public PlansController(IPlannedMealService plannedMealService)
        {
            this.plannedMealService = plannedMealService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? userId = GetUserId();

            if (userId == null)
                return Unauthorized();

            ICollection<PlannedMealResponseData> meals = await plannedMealService.GetAllUserPlannedMealsAsync(userId);

            ICollection<PlannedMealDayViewModel> viewModel = meals
                .GroupBy(meals => meals.PlannedDate)
                .OrderBy(group => group.Key)
                .Select(group => new PlannedMealDayViewModel
                {
                    Date = group.Key.ToString(PlannedMealDisplayDateFormat),
                    Meals = group.OrderBy(meal => meal.Id)
                    .Select(meal => new PlannedMealViewModel
                    {
                        Id = meal.Id,
                        RecipeId = meal.Recipe.Id,
                        Title = meal.Recipe.Title,
                        Description = meal.Recipe.Description,
                        CategoryName = meal.Recipe.CategoryName
                    }).ToArray()
                }).ToArray();

            return View(viewModel);
        }
    }
}
