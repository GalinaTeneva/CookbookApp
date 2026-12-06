using System.ComponentModel.DataAnnotations;

//using static Cookbook.Data.Common.EntityConstants.CategoryEntity;
using static Cookbook.Common.InputValidationConstants.CategoryValidation;
using static Cookbook.Common.ErrorMessages.Category;

namespace Cookbook.Areas.Admin.ViewModels.CategoryManagement
{
    public class AddCategoryInputModel
    {
        [Required(ErrorMessage = NameRequiredMessage)]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = NameLengthMessage)]
        public string Name { get; set; } = null!;
    }
}
