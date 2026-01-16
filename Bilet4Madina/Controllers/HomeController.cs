using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Bilet4Madina.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();

        }
    }
}
