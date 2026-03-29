using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using StepStore.Models;
using StepStore.Repositories;
using StepStore.Services;
using StepStore.ViewModels;

namespace StepStore.Controllers
{
    /// <summary>
    /// MÓDULO DE PAGOS Y CHECKOUT
    /// Patrón Strategy para procesar pago.
    /// Patrón Repository para persistir pedidos.
    /// </summary>
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IPedidoRepository _pedidoRepo;
        private readonly IProductoRepository _productoRepo;

        public CheckoutController()
        {
            _pedidoRepo = new PedidoRepository();
            _productoRepo = new ProductoRepository();
        }

        private CarritoService GetCarrito() => new CarritoService(Session);

        private int GetUsuarioId()
        {
            var cookie = Request.Cookies[FormsAuthentication.FormsCookieName];
            if (cookie == null) return 0;
            var ticket = FormsAuthentication.Decrypt(cookie.Value);
            var parts = ticket?.UserData?.Split('|');
            return parts != null && parts.Length > 0 ? int.Parse(parts[0]) : 0;
        }

        // GET: Checkout
        public ActionResult Index()
        {
            var carrito = GetCarrito();
            if (carrito.TotalItems() == 0)
            {
                TempData["Error"] = "Tu carrito está vacío.";
                return RedirectToAction("Index", "Cart");
            }

            var vm = new CheckoutViewModel
            {
                Items = carrito.ObtenerItems(),
                Total = carrito.TotalPrecio()
            };
            return View(vm);
        }

        // POST: Checkout/Confirmar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirmar(CheckoutViewModel model)
        {
            var carrito = GetCarrito();
            model.Items = carrito.ObtenerItems();
            model.Total = carrito.TotalPrecio();

            if (!ModelState.IsValid)
                return View("Index", model);

            if (model.Items == null || !model.Items.Any())
            {
                TempData["Error"] = "El carrito está vacío.";
                return RedirectToAction("Index", "Cart");
            }

            // Crear pedido
            var pedido = new Pedido
            {
                UsuarioId = GetUsuarioId(),
                DireccionEntrega = model.DireccionEntrega,
                Ciudad = model.Ciudad,
                Departamento = model.Departamento,
                Total = model.Total,
                MetodoPago = "Contra Entrega",
                Items = model.Items.Select(i => new ItemPedido
                {
                    ProductoId = i.ProductoId,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = i.Precio,
                    Talla = i.TallaSeleccionada,
                    Color = i.ColorSeleccionado
                }).ToList()
            };

            // PATRÓN STRATEGY: procesar pago
            var pagoService = new PagoService(model.MetodoPago ?? "contraentrega");
            var resultado = pagoService.ProcesarPago(pedido);

            if (!resultado.Exitoso)
            {
                ModelState.AddModelError("", "Error procesando el pago: " + resultado.Mensaje);
                return View("Index", model);
            }

            pedido.TransaccionId = resultado.TransaccionId;

            // Persistir pedido (REPOSITORY)
            var pedidoCreado = _pedidoRepo.Crear(pedido);

            // Reducir stock de cada producto
            foreach (var item in model.Items)
                _productoRepo.ActualizarStock(item.ProductoId, item.Cantidad);

            // Vaciar carrito
            carrito.Vaciar();

            return RedirectToAction("Confirmacion", new { id = pedidoCreado.PedidoId, mensaje = resultado.Mensaje });
        }

        // GET: Checkout/Confirmacion/5
        public ActionResult Confirmacion(int id, string mensaje)
        {
            var pedido = _pedidoRepo.ObtenerPorId(id);
            if (pedido == null) return HttpNotFound();

            var vm = new ConfirmacionViewModel
            {
                Pedido = pedido,
                Mensaje = mensaje ?? "¡Pedido confirmado!"
            };
            return View(vm);
        }

        // GET: Checkout/Historial
        public ActionResult Historial()
        {
            int usuarioId = GetUsuarioId();
            var pedidos = _pedidoRepo.ObtenerPorUsuario(usuarioId);
            return View(pedidos);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                (_pedidoRepo as IDisposable)?.Dispose();
                (_productoRepo as IDisposable)?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
