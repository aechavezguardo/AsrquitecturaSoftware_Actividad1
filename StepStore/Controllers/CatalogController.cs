using System.Web.Mvc;
using StepStore.Repositories;
using StepStore.ViewModels;

namespace StepStore.Controllers
{
    /// <summary>
    /// MÓDULO DE CATÁLOGO
    /// Patrón MVC + Repository
    /// </summary>
    public class CatalogController : Controller
    {
        private readonly IProductoRepository _productoRepo;

        public CatalogController()
        {
            _productoRepo = new ProductoRepository();
        }

        // GET: Catalog
        public ActionResult Index(string busqueda, string categoria, string marca,
                                   string color, string talla, decimal? precioMax)
        {
            var productos = _productoRepo.Buscar(busqueda, categoria, marca, color, talla, precioMax);

            var vm = new CatalogoViewModel
            {
                Productos = productos,
                Marcas = _productoRepo.ObtenerMarcas(),
                Colores = _productoRepo.ObtenerColores(),
                Busqueda = busqueda,
                Categoria = categoria,
                Marca = marca,
                Color = color,
                Talla = talla,
                PrecioMax = precioMax
            };

            return View(vm);
        }

        // GET: Catalog/Details/5
        public ActionResult Details(int id)
        {
            var producto = _productoRepo.ObtenerPorId(id);
            if (producto == null || !producto.Activo)
                return HttpNotFound();

            var vm = new ProductoViewModel
            {
                Producto = producto,
                TallaSeleccionada = producto.ListaTallas.Count > 0 ? producto.ListaTallas[0] : "",
                ColorSeleccionado = producto.ListaColores.Count > 0 ? producto.ListaColores[0] : "",
                Cantidad = 1
            };
            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _productoRepo is System.IDisposable d)
                d.Dispose();
            base.Dispose(disposing);
        }
    }
}
