namespace Cookbook.Services.Data.Recipe.Request
{
    public class GetAllUserRecipesRequestData
    {
        public string UserId { get; set; } = null!;

        public string? RecipeName { get; set; }

        public string? CategoryName { get; set; }
    }
}
