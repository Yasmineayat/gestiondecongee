using Microsoft.AspNetCore.Mvc;

namespace gestionconge.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirige vers le dashboard si connecté
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}