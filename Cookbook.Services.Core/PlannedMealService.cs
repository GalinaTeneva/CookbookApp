using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.PlannedMeal.Response;
using Cookbook.Services.Data.Recipe.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cookbook.Services.Core
{
    public class PlannedMealService : IPlannedMealService
    {
        private readonly IPlannedMealRepository plannedMealRepository;

        public PlannedMealService(IPlannedMealRepository plannedMealRepository)
        {
            this.plannedMealRepository = plannedMealRepository;
        }

        public async Task<ICollection<PlannedMealResponseData>> GetAllUserPlannedMealsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.", nameof(userId));

            return await plannedMealRepository
                .AllAsNoTracking()
                .Where(pm => pm.UserId == userId)
                .OrderBy(pm => pm.PlannedDate)
                .ThenBy(pm => pm.Id)
                .Select(pm => new PlannedMealResponseData()
                {
                    Id = pm.Id,
                    UserId = pm.UserId,
                    CreatedBy = pm.CreatedBy.Email ?? string.Empty,
                    PlannedDate = pm.PlannedDate,
                    Recipe = new RecipeShortDetailsResponseData()
                    {
                        Id = pm.Recipe.Id,
                        Title = pm.Recipe.Title,
                        Description = pm.Recipe.Description,
                        ImageUrl = pm.Recipe.ImageUrl,
                        CategoryId = pm.Recipe.CategoryId,
                        CategoryName = pm.Recipe.Category.Name,
                        UserId = pm.Recipe.UserId,
                        CreatedBy = pm.Recipe.CreatedBy.Email ?? string.Empty
                    }

                })
                .ToArrayAsync();
        }
    }
}
