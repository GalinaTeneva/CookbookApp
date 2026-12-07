namespace Cookbook.Services.Data.Recipe.Response
{
    public class PagedRecipesResponseData
    {
        public IReadOnlyCollection<GetAllUserRecipesResponseData> Recipes { get; set; } = new List<GetAllUserRecipesResponseData>();

        public int TotalRecipes { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }
    }
}
