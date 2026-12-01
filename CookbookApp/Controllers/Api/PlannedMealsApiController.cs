using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.PlannedMeal.Enums;
using Cookbook.Services.Data.PlannedMeal.Request;
using Cookbook.Services.Data.PlannedMeal.Response;
using Cookbook.Web.ViewModels.PlannedMeal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Cookbook.Controllers.Api
{
    [Route("api/Plans")]
    [ApiController]
    [Authorize]
    [ValidateAntiForgeryToken]
    public class PlannedMealsApiController : ControllerBase
    {
        private readonly IPlannedMealService plannedMealService;

        public PlannedMealsApiController(
            IPlannedMealService plannedMealService)
        {
            this.plannedMealService = plannedMealService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult> ScheduleMeal([FromBody] PlannedMealInputModel request)
        {
            string? userId = GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            MealPlanEntryRequestData requestData = new MealPlanEntryRequestData
            {
                UserId = userId,
                RecipeId = request.RecipeId,
                PlannedDate = request.PlannedDate
            };

            PlannedMealServiceStatusResponseModel response = await plannedMealService.ScheduleMealAsync(requestData);

            return response.Status switch
            {
                PlannedMealServiceResponseStatus.Success => StatusCode(StatusCodes.Status201Created),
                PlannedMealServiceResponseStatus.AlreadyScheduled or
                PlannedMealServiceResponseStatus.NotFound or
                PlannedMealServiceResponseStatus.InvalidRequest
                => CreateProblemResponse(StatusCodes.Status400BadRequest, "The meal could not be scheduled.", response),

                _ => CreateProblemResponse(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult> CancelPlannedMeal([FromQuery] PlannedMealInputModel request)
        {
            string? userId = GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            MealPlanEntryRequestData requestData = new MealPlanEntryRequestData
            {
                UserId = userId,
                RecipeId = request.RecipeId,
                PlannedDate = request.PlannedDate
            };

            PlannedMealServiceStatusResponseModel response = await plannedMealService.CancelPlannedMealAsync(requestData);

            return response.Status switch
            {
                PlannedMealServiceResponseStatus.Success => NoContent(),
                PlannedMealServiceResponseStatus.NotFound or
                PlannedMealServiceResponseStatus.InvalidRequest 
                => CreateProblemResponse(StatusCodes.Status400BadRequest, "The planned meal could not be cancelled."),

                _ => CreateProblemResponse(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };
        }

        [HttpGet("status")]
        [IgnoreAntiforgeryToken]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetPlannedMealStatus([FromQuery] PlannedMealInputModel request)
        {
            string? userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            MealPlanEntryRequestData requestData = new MealPlanEntryRequestData
            {
                UserId = userId,
                RecipeId = request.RecipeId,
                PlannedDate = request.PlannedDate
            };

            try
            {
                bool isPlanned = await plannedMealService.IsMealPlannedAsync(requestData);

                return Ok(new { isPlanned });
            }
            catch(ValidationException ve)
            {
                return CreateProblemResponse(StatusCodes.Status400BadRequest, ve.Message);
            }
            catch (Exception)
            {
                return CreateProblemResponse(StatusCodes.Status500InternalServerError, "Unable to check the meal plan.");
            }
        }

        private ObjectResult CreateProblemResponse(int statusCode, string title, PlannedMealServiceStatusResponseModel? response = null)
        {
            ProblemDetails problem = new ProblemDetails()
            {
                Status = statusCode,
                Title = title
            };

            if (response != null)
                problem.Extensions["errors"] = response.ErrorMessages.ToArray();

            ObjectResult result = new ObjectResult(problem)
            {
                StatusCode = statusCode
            };

            result.ContentTypes.Add(("application/problem+json"));

            return result;
        }


        private string? GetUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
