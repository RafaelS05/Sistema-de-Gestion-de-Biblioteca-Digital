using Microsoft.AspNetCore.Mvc;
using Proyecto_PrograAvanzadaWeb.Filters;
using Proyecto_PrograAvanzadaWeb.Models;
using System.Diagnostics;

namespace Proyecto_PrograAvanzadaWeb.Controllers
{
    [SessionAuthorize]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Homepage()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
