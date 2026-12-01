using Cookbook.Services.Data.PlannedMeal.Enums;

namespace Cookbook.Services.Data.PlannedMeal.Response
{
    public class PlannedMealServiceStatusResponseModel
    {
        public PlannedMealServiceResponseStatus Status { get; set; }

        public IEnumerable<string> ErrorMessages { get; set; }
            = Array.Empty<string>();
    }
}
