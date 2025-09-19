using Microsoft.AspNetCore.Mvc;

namespace CampusManagement.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
