using Cookbook.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using static Cookbook.Common.ApplicationConstants;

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

        [HttpPost]
        public async Task<IActionResult> AssignRole(UserRoleInputModel inputModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            IdentityUser? dbUser = await userManager.FindByIdAsync(inputModel.UserId);

            if(dbUser == null)
            {
                TempData[ErrorNotificationKey] = "The user you are trying to modify no longer exists!";
                return RedirectToAction(nameof(Index));
            }

            bool userInRole = await userManager.IsInRoleAsync(dbUser, inputModel.RoleName);

            if(userInRole)
            {
                TempData[WarningNotificationKey] = "User is already in role!";
                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.AddToRoleAsync(dbUser, inputModel.RoleName);

            if(!result.Succeeded)
            {
                TempData[ErrorNotificationKey] = "Unexpected error occurred! Please try again later!";
                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessNotificationKey] = "User role assigned successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
