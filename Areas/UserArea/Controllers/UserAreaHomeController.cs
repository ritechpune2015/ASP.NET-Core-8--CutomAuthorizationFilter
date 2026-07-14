using CutomAuthorizationFilter.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CutomAuthorizationFilter.Areas.UserArea.Controllers
{

    [Area("UserArea")]
    public class UserAreaHomeController : Controller
    {
        IProduct repo;
        public UserAreaHomeController(IProduct repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            return View(await this.repo.GetProducts());
        }
    }
}
