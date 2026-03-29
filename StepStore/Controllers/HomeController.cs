using System.Web.Mvc;

namespace StepStore.Controllers
{
    /// <summary>
    /// PATRÓN MVC - Controlador de la página principal.
    /// </summary>
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Catalog");
        }

        public ActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }
    }
}
