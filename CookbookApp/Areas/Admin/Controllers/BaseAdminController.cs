using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using static Cookbook.Common.ApplicationConstants;

namespace Cookbook.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = AdminRoleName)]
    [AutoValidateAntiforgeryToken]
    public abstract class BaseAdminController : Controller
    {
    }
}
