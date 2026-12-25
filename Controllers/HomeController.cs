
using Microsoft.AspNetCore.Mvc;

namespace TP2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Movie");
            }

            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }
    }
}
