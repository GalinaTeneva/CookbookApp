using Cookbook.Data.Models;
using Cookbook.Data.Repository.Contracts;
using Cookbook.Services.Core.Contracts;
using Cookbook.Services.Data.Category.Enums;
using Cookbook.Services.Data.Category.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static Cookbook.Common.InputValidationConstants.CategoryValidation;

namespace Cookbook.Services.Core
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly ILogger<CategoryService> logger;

        public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
        {
            this.categoryRepository = categoryRepository;
            this.logger = logger;
        }

        public async Task<IEnumerable<GetCategoryResponseData>> GetAllCategoriesAsync()
        {
            return await categoryRepository
                .AllAsNoTracking()
                .Select(c => new GetCategoryResponseData()
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .OrderBy(c => c.Name)
                .ToArrayAsync();
        }

        public async Task<CategoryServiceStatusResponseModel> AddCategoryAsync(string name)
        {
            CategoryServiceStatusResponseModel response = new CategoryServiceStatusResponseModel
            {
                Status = CategoryServiceResponseStatus.GeneralError
            };

            string trimmedName = name?.Trim() ?? string.Empty;

            if (trimmedName.Length < NameMinLength || trimmedName.Length > NameMaxLength)
            {
                response.Status = CategoryServiceResponseStatus.InvalidRequest;
                return response;
            }

            try
            {
                Category newCategory = new Category
                {
                    Name = trimmedName
                };

                await categoryRepository.AddAsync(newCategory);
                await categoryRepository.SaveChangesAsync();

                response.Status = CategoryServiceResponseStatus.Success;
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while adding a new category.");
                response.Status = CategoryServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string> { ex.Message };
            }

            return response;
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await categoryRepository
                .AllAsNoTracking()
                .AnyAsync(c => c.Id == categoryId);
        }

        public async Task<GetCategoryResponseData?> GetCategoryByIdAsync(int categoryId)
        {
            return await categoryRepository
                .AllAsNoTracking()
                .Where(c => c.Id == categoryId)
                .Select(c => new GetCategoryResponseData
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .SingleOrDefaultAsync();
        }

        public async Task<CategoryServiceStatusResponseModel> EditCategoryAsync(int categoryId, string name)
        {
            CategoryServiceStatusResponseModel response = new CategoryServiceStatusResponseModel
            {
                Status = CategoryServiceResponseStatus.GeneralError
            };

            if (categoryId <= 0)
                return response;

            string trimmedName = name?.Trim() ?? string.Empty;

            if (trimmedName.Length < NameMinLength || trimmedName.Length > NameMaxLength)
            {
                response.Status = CategoryServiceResponseStatus.InvalidRequest;
                return response;
            }

            try
            {
                Category? category = await categoryRepository.GetAll()
                    .SingleOrDefaultAsync(c => c.Id == categoryId);

                if (category == null)
                {
                    response.Status = CategoryServiceResponseStatus.NotFound;
                    return response;
                }

                category.Name = trimmedName;

                await categoryRepository.SaveChangesAsync();

                response.Status = CategoryServiceResponseStatus.Success;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while editing category {CategoryId}.", categoryId);

                response.Status = CategoryServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string> { ex.Message };
            }

            return response;
        }

        public async Task<CategoryServiceStatusResponseModel> DeleteCategoryAsync(int categoryId)
        {
            CategoryServiceStatusResponseModel response = new CategoryServiceStatusResponseModel
            {
                Status = CategoryServiceResponseStatus.GeneralError
            };

            if(categoryId <= 0)
            {
                response.Status = CategoryServiceResponseStatus.InvalidRequest;
                return response;
            }

            try
            {
                Category? category = await categoryRepository
                    .GetAll()
                    .SingleOrDefaultAsync(c => c.Id == categoryId);

                if(category == null)
                {
                    response.Status = CategoryServiceResponseStatus.NotFound;
                    return response;
                }

                bool isInUse = await categoryRepository
                    .AllAsNoTracking()
                    .AnyAsync(c => c.Id == categoryId && c.Recipes.Any());

                if(isInUse)
                {
                    response.Status = CategoryServiceResponseStatus.InvalidRequest;
                    return response;
                }

                categoryRepository.Remove(category);
                await categoryRepository.SaveChangesAsync();

                response.Status = CategoryServiceResponseStatus.Success;
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while deleting category {CategoryId}.", categoryId);

                response.Status = CategoryServiceResponseStatus.GeneralError;
                response.ErrorMessages = new List<string> { ex.Message };
            }

            return response;
        }
    }
}
