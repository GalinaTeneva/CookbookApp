using System.ComponentModel.DataAnnotations;

namespace Cookbook.Areas.Admin.ViewModels.CategoryManagement
{
    public class CategoryManagementEntryViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;
    }
}
