using Microsoft.AspNetCore.Mvc;

namespace PROJECT.Controllers
{
    public class AdminDashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}