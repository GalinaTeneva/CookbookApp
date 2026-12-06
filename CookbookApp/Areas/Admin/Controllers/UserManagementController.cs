using Cookbook.Areas.Admin.ViewModels;
using Cookbook.Data.Migrations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using static Cookbook.Common.ApplicationConstants;
using static Cookbook.Common.NotificationMessages;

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
                TempData[ErrorNotificationKey] = UserNotFound;
                return RedirectToAction(nameof(Index));
            }

            bool userInRole = await userManager.IsInRoleAsync(dbUser, inputModel.RoleName);

            if(userInRole)
            {
                TempData[WarningNotificationKey] = UserAlreadyInRole;
                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.AddToRoleAsync(dbUser, inputModel.RoleName);

            if(!result.Succeeded)
            {
                TempData[ErrorNotificationKey] = UnexpectedError;
                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessNotificationKey] = RoleAssignedSuccessfully;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveRole(UserRoleInputModel inputModel)
        {

            if (!ModelState.IsValid)
                return BadRequest();

            IdentityUser? dbUser = await userManager.FindByIdAsync(inputModel.UserId);

            if(dbUser == null)
            {
                TempData[ErrorNotificationKey] = UserNotFound;
                return RedirectToAction(nameof(Index));
            }

            IdentityRole? dbRole = await roleManager.FindByNameAsync(inputModel.RoleName);

            if(dbRole == null)
            {
                TempData[ErrorNotificationKey] = RoleNotFound;
                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.RemoveFromRoleAsync(dbUser, inputModel.RoleName);

            if(!result.Succeeded)
            {
                TempData[ErrorNotificationKey] = UnexpectedError;
                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessNotificationKey] = RoleRemovedSuccessfully;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser([FromForm] string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest();

            IdentityUser? dbUser = await userManager.FindByIdAsync(userId);

            if(dbUser == null)
            {
                TempData[ErrorNotificationKey] = UserNotFound;
                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.DeleteAsync(dbUser);

            if(!result.Succeeded)
            {
                TempData[ErrorNotificationKey] = UnexpectedError;
                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessNotificationKey] = UserDeletedSuccessfully;

            return RedirectToAction(nameof(Index));
        }
    }
}
