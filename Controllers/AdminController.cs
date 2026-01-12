using Microsoft.AspNetCore.Mvc;

namespace M5CLogistics.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
