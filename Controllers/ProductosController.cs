
using Microsoft.AspNetCore.Mvc;

namespace LaEconomicaMVC.Controllers
{
    public class ProductosController : Controller
    {
        // Página principal de productos
        public IActionResult Index()
        {
            return View();
        }

        // Página de ofertas generales
        public IActionResult Ofertas()
        {
            return View();
        }

        // Ruta personalizada SEO-Friendly
        // Facilita que los usuarios recuerden la dirección de las promociones.
        [Route("promociones-del-mes/barrio-norte")]
        public IActionResult OfertasEspeciales()
        {
            ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";

            return View();
        }
    }
}
