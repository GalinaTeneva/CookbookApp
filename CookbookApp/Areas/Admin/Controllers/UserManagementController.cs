using Cookbook.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Areas.Admin.Controllers
{
    public class UserManagementController : BaseAdminController
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserManagementController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<UserManagementEntryViewModel> indexViewModel = await userManager
                .Users
                .AsSplitQuery()
                .Select(u => new UserManagementEntryViewModel
                {
                    Id = u.Id,
                    Email = u.Email ?? "Email not set."
                })
                .ToArrayAsync();

            foreach (var userVm in indexViewModel)
            {
                IdentityUser identityUser = (await userManager.FindByIdAsync(userVm.Id))!;
                userVm.Roles = await userManager.GetRolesAsync(identityUser);
            }
            string[] applicationRoles = await roleManager.Roles
                .OrderBy(r => r.Name)
                .Select(r => r.Name!)
                .ToArrayAsync();

            ViewData["ApplicationRoles"] = applicationRoles;

            return View(indexViewModel);
        }
    }
}
