using Cookbook.Services.Data.PlannedMeal.Request;
using Cookbook.Services.Data.PlannedMeal.Response;

namespace Cookbook.Services.Core.Contracts
{
    public interface IPlannedMealService
    {
        Task<ICollection<PlannedMealResponseData>> GetAllUserPlannedMealsAsync(string userId);

        Task<PlannedMealServiceStatusResponseModel> ScheduleMealAsync(MealPlanEntryRequestData requestData);

        Task<PlannedMealServiceStatusResponseModel> CancelPlannedMealAsync(MealPlanEntryRequestData requestData);

        Task<bool> IsMealPlannedAsync(MealPlanEntryRequestData requestData);
    }
}
