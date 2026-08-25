using Microsoft.AspNetCore.Mvc;

namespace Rentals.Controllers
{
    public class RaporController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
