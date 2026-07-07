using Microsoft.AspNetCore.Mvc;

namespace VisitApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Error()
        {
            return View();
        }
    }
}
