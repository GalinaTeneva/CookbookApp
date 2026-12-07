namespace Cookbook.Web.ViewModels.Recipe
{
    public class RecipeSearchViewModel
    {
        public string? RecipeName { get; set; }

        public string? CategoryName { get; set; }

        public IReadOnlyCollection<MyRecipesViewModel> Recipes { get; set; } = new List<MyRecipesViewModel>();

        public bool HasFilters => !string.IsNullOrWhiteSpace(RecipeName) || !string.IsNullOrWhiteSpace(CategoryName);

        public int TotalRecipes { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
