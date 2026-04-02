using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ViewActionWays.Models;

namespace ViewActionWays.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

    }
}
