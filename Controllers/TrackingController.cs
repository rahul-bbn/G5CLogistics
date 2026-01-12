using Microsoft.AspNetCore.Mvc;

namespace M5CLogistics.Controllers
{
    public class TrackingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
