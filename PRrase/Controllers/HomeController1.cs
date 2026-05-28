using Microsoft.AspNetCore.Mvc;

namespace PRrase.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
