using System.Linq;
using System.Web.Mvc;
using StepStore.Models;
using StepStore.Repositories;
using StepStore.ViewModels;

namespace StepStore.Controllers
{
    /// <summary>
    /// MÓDULO ADMINISTRATIVO
    /// Acceso restringido solo a usuarios con rol "admin".
    /// CRUD completo de productos + gestión de pedidos.
    /// </summary>
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IProductoRepository _productoRepo;
        private readonly IPedidoRepository _pedidoRepo;
        private readonly IUsuarioRepository _usuarioRepo;

        public AdminController()
        {
            _productoRepo = new ProductoRepository();
            _pedidoRepo = new PedidoRepository();
            _usuarioRepo = new UsuarioRepository();
        }

        private bool EsAdmin()
        {
            var cookie = Request.Cookies[System.Web.Security.FormsAuthentication.FormsCookieName];
            if (cookie == null) return false;
            var ticket = System.Web.Security.FormsAuthentication.Decrypt(cookie.Value);
            var parts = ticket?.UserData?.Split('|');
            return parts != null && parts.Length > 1 && parts[1] == "admin";
        }

        // GET: Admin
        public ActionResult Index()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var pedidos = _pedidoRepo.ObtenerTodos().ToList();
            var vm = new AdminDashboardViewModel
            {
                TotalProductos = _productoRepo.ObtenerTodos().Count(),
                TotalPedidos = pedidos.Count,
                TotalIngresos = pedidos.Sum(p => p.Total),
                TotalUsuarios = _usuarioRepo.ObtenerTodos().Count(),
                PedidosPendientes = pedidos.Count(p => p.Estado == "Pendiente"),
                UltimosPedidos = pedidos.Take(5),
                ProductosBajoStock = _productoRepo.ObtenerBajoStock()
            };
            return View(vm);
        }

        // GET: Admin/Productos
        public ActionResult Productos()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            return View(_productoRepo.ObtenerTodos());
        }

        // GET: Admin/CrearProducto
        public ActionResult CrearProducto()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            return View(new AdminProductoViewModel());
        }

        // POST: Admin/CrearProducto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CrearProducto(AdminProductoViewModel vm)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(vm);

            var producto = new Producto
            {
                Nombre = vm.Nombre,
                Marca = vm.Marca,
                Categoria = vm.Categoria,
                Precio = vm.Precio,
                Stock = vm.Stock,
                Descripcion = vm.Descripcion,
                Tallas = vm.Tallas,
                Colores = vm.Colores,
                Icono = vm.Icono ?? "👟",
                Rating = vm.Rating,
                Activo = true
            };

            _productoRepo.Agregar(producto);
            TempData["Success"] = $"Producto '{producto.Nombre}' creado exitosamente.";
            return RedirectToAction("Productos");
        }

        // GET: Admin/EditarProducto/5
        public ActionResult EditarProducto(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            var producto = _productoRepo.ObtenerPorId(id);
            if (producto == null) return HttpNotFound();

            var vm = new AdminProductoViewModel
            {
                Nombre = producto.Nombre,
                Marca = producto.Marca,
                Categoria = producto.Categoria,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Descripcion = producto.Descripcion,
                Tallas = producto.Tallas,
                Colores = producto.Colores,
                Icono = producto.Icono,
                Rating = producto.Rating
            };
            ViewBag.ProductoId = id;
            return View(vm);
        }

        // POST: Admin/EditarProducto/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarProducto(int id, AdminProductoViewModel vm)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) { ViewBag.ProductoId = id; return View(vm); }

            var producto = new Producto
            {
                ProductoId = id,
                Nombre = vm.Nombre,
                Marca = vm.Marca,
                Categoria = vm.Categoria,
                Precio = vm.Precio,
                Stock = vm.Stock,
                Descripcion = vm.Descripcion,
                Tallas = vm.Tallas,
                Colores = vm.Colores,
                Icono = vm.Icono ?? "👟",
                Rating = vm.Rating,
                Activo = true
            };

            _productoRepo.Actualizar(producto);
            TempData["Success"] = $"Producto '{producto.Nombre}' actualizado.";
            return RedirectToAction("Productos");
        }

        // POST: Admin/EliminarProducto/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarProducto(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            var producto = _productoRepo.ObtenerPorId(id);
            if (producto != null)
            {
                _productoRepo.Eliminar(id);
                TempData["Success"] = $"Producto '{producto.Nombre}' eliminado.";
            }
            return RedirectToAction("Productos");
        }

        // GET: Admin/Pedidos
        public ActionResult Pedidos()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            return View(_pedidoRepo.ObtenerTodos());
        }

        // POST: Admin/ActualizarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ActualizarEstado(int pedidoId, string estado)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");
            _pedidoRepo.ActualizarEstado(pedidoId, estado);
            TempData["Success"] = "Estado del pedido actualizado.";
            return RedirectToAction("Pedidos");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                (_productoRepo as System.IDisposable)?.Dispose();
                (_pedidoRepo as System.IDisposable)?.Dispose();
                (_usuarioRepo as System.IDisposable)?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
