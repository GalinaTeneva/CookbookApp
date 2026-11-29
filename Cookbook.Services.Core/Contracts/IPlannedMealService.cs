using Cookbook.Services.Data.PlannedMeal.Response;

namespace Cookbook.Services.Core.Contracts
{
    public interface IPlannedMealService
    {
        Task<ICollection<PlannedMealResponseData>> GetAllUserPlannedMealsAsync(string userId);
    }
}
