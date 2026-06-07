using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Tarea4Identity.Controllers
{
    [Authorize]
    public class ZonaPrivadaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}