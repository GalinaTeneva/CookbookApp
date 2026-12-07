using Cookbook.Areas.Admin.ViewModels.CategoryManagement;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.Category.Enums;
using Cookbook.Services.Data.Category.Response;
using Microsoft.AspNetCore.Mvc;

using static Cookbook.Common.ErrorMessages;
using static Cookbook.Common.NotificationMessages;
using static Cookbook.Common.ApplicationConstants;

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
            IEnumerable<GetCategoryResponseData> allCategories = await categoryService
                .GetAllCategoriesAsync();

            IEnumerable<CategoryManagementEntryViewModel> categoryViewModels = allCategories
                .Select(c => new CategoryManagementEntryViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                });

            return View(categoryViewModels);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new AddCategoryInputModel());
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddCategoryInputModel inputModel)
        {
            if (!ModelState.IsValid)
                return View(inputModel);

            CategoryServiceStatusResponseModel statusResponse = await categoryService.AddCategoryAsync(inputModel.Name);

            if (statusResponse.Status == CategoryServiceResponseStatus.InvalidRequest)
            {
                ModelState.AddModelError(string.Empty, InvalidCategoryInformation);
                return View(inputModel);
            }

            if (statusResponse.Status != CategoryServiceResponseStatus.Success)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
                return View(inputModel);
            }

            TempData[SuccessNotificationKey] = CategoryAddedSuccessfully;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            GetCategoryResponseData? category = await categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            EditCategoryInputModel inputModel = new EditCategoryInputModel()
            {
                Id = category.Id,
                Name = category.Name,
            };

            return View(inputModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditCategoryInputModel inputModel)
        {
            if(id <= 0 || id != inputModel.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(inputModel);

            CategoryServiceStatusResponseModel statusResponse = await categoryService.EditCategoryAsync(id, inputModel.Name);

            if (statusResponse.Status == CategoryServiceResponseStatus.NotFound)
                return NotFound();

            if (statusResponse.Status == CategoryServiceResponseStatus.InvalidRequest)
            {
                ModelState.AddModelError(string.Empty, InvalidCategoryInformation);
                return View(inputModel);
            }

            if(statusResponse.Status != CategoryServiceResponseStatus.Success)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
                return View(inputModel);
            }

            TempData[SuccessNotificationKey] = CategoryEditedSuccessfully;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete (int id)
        {
            if(id <= 0)
            return BadRequest();

            GetCategoryResponseData? category = await categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            CategoryManagementEntryViewModel viewModel = new CategoryManagementEntryViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(viewModel);
        }

        [HttpPost]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest();

            GetCategoryResponseData? category = await categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            CategoryServiceStatusResponseModel statusResponse = await categoryService.DeleteCategoryAsync(id);

            if (statusResponse.Status == CategoryServiceResponseStatus.Success)
            {
                TempData[SuccessNotificationKey] = CategoryDeletedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            

            CategoryManagementEntryViewModel viewModel = new CategoryManagementEntryViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            if(statusResponse.Status == CategoryServiceResponseStatus.InvalidRequest)
            {
                ModelState.AddModelError(string.Empty, CategoryCanNotBeDeleted);
            }

            if(statusResponse.Status == CategoryServiceResponseStatus.GeneralError)
            {
                ModelState.AddModelError(string.Empty, GeneralErrorMessage);
            }

            return View(nameof(Delete), viewModel);
        }
    }
}
