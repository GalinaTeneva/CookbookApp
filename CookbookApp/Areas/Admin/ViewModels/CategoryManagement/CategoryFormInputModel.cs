using System.ComponentModel.DataAnnotations;

using static Cookbook.Common.InputValidationConstants.CategoryValidation;
using static Cookbook.Common.ErrorMessages.Category;

namespace Cookbook.Areas.Admin.ViewModels.CategoryManagement
{
    public class CategoryFormInputModel
    {
        [Required(ErrorMessage = NameRequiredMessage)]
        [StringLength(NameMaxLength, MinimumLength = NameMinLength, ErrorMessage = NameLengthMessage)]
        public string Name { get; set; } = null!;
    }
}
