using Cookbook.Areas.Admin.ViewModels.CategoryManagement;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.Genre;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Areas.Admin.Controllers
{
    public class CategoryManagementController : BaseAdminController
    {
        private readonly ICategoryService categoryService;

        public CategoryManagementController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<GetAllCategoriesResponseData> allCategories = await categoryService
                .GetAllCategoriesAsync();

            IEnumerable<CategoryManagementEntryViewModel> categoryViewModels = allCategories
                .Select(c => new CategoryManagementEntryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                });

            return View(categoryViewModels);
        }
    }
}
