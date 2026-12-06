using Cookbook.Services.Data.Category.Response;

namespace Cookbook.Services.Core.Contracts
{
    public interface ICategoryService
    {
        Task<IEnumerable<GetCategoryResponseData>> GetAllCategoriesAsync();

        Task<bool> CategoryExistsAsync(int categoryId);

        Task<CategoryServiceStatusResponseModel> AddCategoryAsync(string name);
    }
}
