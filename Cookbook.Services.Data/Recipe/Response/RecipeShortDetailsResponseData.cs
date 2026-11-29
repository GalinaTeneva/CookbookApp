namespace Cookbook.Services.Data.Recipe.Response
{
    public class RecipeShortDetailsResponseData
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public string UserId { get; set; } = null!;

        public string CreatedBy { get; set; } = null!;
    }
}
