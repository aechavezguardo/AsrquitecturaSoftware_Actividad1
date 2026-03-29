using System.Web.Mvc;
using StepStore.Repositories;
using StepStore.Services;
using StepStore.ViewModels;

namespace StepStore.Controllers
{
    /// <summary>
    /// MÓDULO DE CARRITO
    /// Gestiona sesión de carrito con CarritoService
    /// </summary>
    public class CartController : Controller
    {
        private readonly IProductoRepository _productoRepo;

        public CartController()
        {
            _productoRepo = new ProductoRepository();
        }

        private CarritoService GetCarritoService()
        {
            return new CarritoService(Session);
        }

        // GET: Cart
        public ActionResult Index()
        {
            var svc = GetCarritoService();
            var vm = new CarritoViewModel
            {
                Items = svc.ObtenerItems(),
                Total = svc.TotalPrecio(),
                TotalItems = svc.TotalItems()
            };
            return View(vm);
        }

        // POST: Cart/Agregar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Agregar(int productoId, int cantidad, string talla, string color)
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "Debes iniciar sesion para agregar productos al carrito.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "Catalog", new { id = productoId }) });
            }

            var producto = _productoRepo.ObtenerPorId(productoId);
            if (producto == null)
                return HttpNotFound();

            if (producto.Stock < cantidad)
            {
                TempData["Error"] = $"Stock insuficiente. Solo quedan {producto.Stock} unidades.";
                return RedirectToAction("Details", "Catalog", new { id = productoId });
            }

            GetCarritoService().Agregar(producto, cantidad, talla, color);
            TempData["Success"] = $"{producto.Nombre} agregado al carrito.";
            return RedirectToAction("Details", "Catalog", new { id = productoId });
        }

        // POST: Cart/Actualizar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Actualizar(int productoId, string talla, string color, int cantidad)
        {
            GetCarritoService().ActualizarCantidad(productoId, talla, color, cantidad);
            return RedirectToAction("Index");
        }

        // POST: Cart/Eliminar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Eliminar(int productoId, string talla, string color)
        {
            GetCarritoService().Eliminar(productoId, talla, color);
            TempData["Info"] = "Producto eliminado del carrito.";
            return RedirectToAction("Index");
        }

        // POST: Cart/Vaciar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Vaciar()
        {
            GetCarritoService().Vaciar();
            return RedirectToAction("Index");
        }

        // AJAX: Cart/Cantidad - retorna badge count
        public JsonResult Cantidad()
        {
            return Json(new { cantidad = GetCarritoService().TotalItems() }, JsonRequestBehavior.AllowGet);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _productoRepo is System.IDisposable d)
                d.Dispose();
            base.Dispose(disposing);
        }
    }
}
