using CutomAuthorizationFilter.Repositories;
using CutomAuthorizationFilter.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace CutomAuthorizationFilter.Controllers
{
    public class AccountsController : Controller
    {
        IUser repo;
        public AccountsController(IUser repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM rec)
        {
            if (ModelState.IsValid)
            {
                var res=await this.repo.Login(rec);
                if (res.IsSuccess)
                {
                    return RedirectToAction("Index", "UserAreaHome", new { area = "UserArea" });
                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                }
            }
            return View(rec);
        }
    }
}
