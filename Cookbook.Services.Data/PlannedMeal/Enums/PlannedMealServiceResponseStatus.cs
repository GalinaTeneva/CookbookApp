namespace Cookbook.Services.Data.PlannedMeal.Enums
{
    public enum PlannedMealServiceResponseStatus
    {
        Success = 0,
        AlreadyScheduled = 1,
        NotFound = 2,
        InvalidRequest = 3,
        GeneralError = 4
    }
}
