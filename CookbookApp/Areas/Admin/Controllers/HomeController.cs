using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Areas.Admin.Controllers
{
    public class HomeController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
