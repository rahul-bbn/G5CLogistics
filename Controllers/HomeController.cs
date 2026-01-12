using Microsoft.AspNetCore.Mvc;

namespace M5CLogistics.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
