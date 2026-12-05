using Cookbook.Data.Migrations;
using System.ComponentModel.DataAnnotations;

namespace Cookbook.Areas.Admin.ViewModels
{
    public class UserRoleInputModel
    {
        [Required]
        public string UserId { get; set; } = null!;

        [Required]
        public string RoleName { get; set; } = null!; 
    }
}
