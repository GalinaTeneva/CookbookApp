using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.PlannedMeal.Enums;
using Cookbook.Services.Data.PlannedMeal.Request;
using Cookbook.Services.Data.PlannedMeal.Response;
using Cookbook.Services.Data.Recipe.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

using static Cookbook.Common.ErrorMessages.PlannedMealServiceErrorMessages;
using static Cookbook.Common.ErrorMessages.PlannedMeal;

namespace Cookbook.Services.Core
{
    public class PlannedMealService : IPlannedMealService
    {
        private readonly IPlannedMealRepository plannedMealRepository;
        private readonly IRecipeRepository recipeRepository;
        private readonly ILogger<PlannedMealService> logger;

        public PlannedMealService(IPlannedMealRepository plannedMealRepository, IRecipeRepository recipeRepository, ILogger<PlannedMealService> logger)
        {
            this.plannedMealRepository = plannedMealRepository;
            this.recipeRepository = recipeRepository;
            this.logger = logger;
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

        public async Task<PlannedMealServiceStatusResponseModel> ScheduleMealAsync(MealPlanEntryRequestData requestData)
        {
            PlannedMealServiceStatusResponseModel response = new PlannedMealServiceStatusResponseModel
            {
                Status = PlannedMealServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string>()
            };

            try
            {
                ValidateRequest(requestData);

                bool canAccessRecipe = await recipeRepository
                    .AllAsNoTracking()
                    .AnyAsync(recipe => recipe.Id == requestData.RecipeId && recipe.UserId == requestData.UserId);

                if (!canAccessRecipe)
                {
                    response.Status = PlannedMealServiceResponseStatus.NotFound;
                    response.ErrorMessages = new List<string> { RecipeNotFound };
                    return response;
                }

                bool alreadyScheduled = await plannedMealRepository
                    .AllAsNoTracking()
                    .AnyAsync(pm =>
                    pm.UserId == requestData.UserId &&
                    pm.RecipeId == requestData.RecipeId &&
                    pm.PlannedDate == requestData.PlannedDate);

                if (alreadyScheduled)
                {
                    response.Status = PlannedMealServiceResponseStatus.AlreadyScheduled;
                    response.ErrorMessages = new List<string> { RecipeAlreadyPlanned };

                    return response;
                }

                PlannedMeal plannedMeal = new PlannedMeal()
                {
                    UserId = requestData.UserId,
                    RecipeId = requestData.RecipeId,
                    PlannedDate = requestData.PlannedDate
                };

                await plannedMealRepository.AddAsync(plannedMeal);
                await plannedMealRepository.SaveChangesAsync();
                response.Status = PlannedMealServiceResponseStatus.Success;
            }
            catch (ValidationException ve)
            {
                response.Status = PlannedMealServiceResponseStatus.InvalidRequest;
                response.ErrorMessages = new List<string> { ve.Message };
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while scheduling a meal.");
                response.Status = PlannedMealServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string> { e.Message };
            }

            return response;
        }

        public async Task<PlannedMealServiceStatusResponseModel> CancelPlannedMealAsync(MealPlanEntryRequestData requestData)
        {
            PlannedMealServiceStatusResponseModel response = new PlannedMealServiceStatusResponseModel
            {
                Status = PlannedMealServiceResponseStatus.GeneralError,
                ErrorMessages = new List<string>()
            };

            try
            {
                ValidateRequest(requestData);

                PlannedMeal? plannedMeal = await plannedMealRepository
                    .GetAll()
                    .SingleOrDefaultAsync(pm =>
                    pm.UserId == requestData.UserId &&
                    pm.RecipeId == requestData.RecipeId &&
                    pm.PlannedDate == requestData.PlannedDate);

                if(plannedMeal == null)
                {
                    response.Status = PlannedMealServiceResponseStatus.NotFound;
                    response.ErrorMessages = new List<string> { PlannedMealNotFound };
                    return response;
                }

                plannedMealRepository.Remove(plannedMeal);
                await plannedMealRepository.SaveChangesAsync();
                response.Status = PlannedMealServiceResponseStatus.Success;
            }
            catch(ValidationException ve)
            {
                response.Status = PlannedMealServiceResponseStatus.InvalidRequest;
                response.ErrorMessages = new List<string> { (ve.Message)};
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while cancelling a planned meal.");
                response.Status = PlannedMealServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string> { e.Message };
            }

            return response;
        }

        public async Task<bool> IsMealPlannedAsync(MealPlanEntryRequestData requestData)
        {
            ValidateRequest(requestData);

            try
            {
                bool canAccessRecipe = await recipeRepository
                    .AllAsNoTracking()
                    .AnyAsync(r => r.Id == requestData.RecipeId && r.UserId == requestData.UserId);

                if (!canAccessRecipe)
                    throw new ValidationException(RecipeNotFound);

                return await plannedMealRepository
                    .AllAsNoTracking()
                    .AnyAsync(pm => pm.UserId == requestData.UserId &&
                    pm.RecipeId == requestData.RecipeId &&
                    pm.PlannedDate == requestData.PlannedDate);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception e)
            {
                logger.LogError(e, "An error occurred while checking a planned meal.");
                throw;
            }
        }

        private static void ValidateRequest(MealPlanEntryRequestData requestData)
        {
            if (requestData == null)
                throw new ValidationException();

            if (string.IsNullOrWhiteSpace(requestData.UserId))
                throw new ValidationException(UserIdRequiredMessage);

            if (requestData.RecipeId <= 0)
                throw new ValidationException(RecipeIdRequiredMessage);

            if (requestData.PlannedDate == default)
                throw new ValidationException(PlannedDateRequiredMessage);
        }

        
    }
}
