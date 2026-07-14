using Microsoft.AspNetCore.Mvc;

namespace CutomAuthorizationFilter.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
