using Microsoft.AspNetCore.Mvc;

namespace EC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}