using System;
using System.Collections.Generic;
using System.Linq;
using StepStore.Models;

namespace StepStore.Repositories
{
    /// <summary>
    /// PATRÓN REPOSITORY: Implementación concreta.
    /// Toda la lógica de acceso a datos de Producto está centralizada aquí.
    /// </summary>
    public class ProductoRepository : IProductoRepository, IDisposable
    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository()
        {
            _context = new ApplicationDbContext();
        }

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Producto> ObtenerTodos()
        {
            return _context.Productos.Where(p => p.Activo).OrderBy(p => p.Nombre).ToList();
        }

        public IEnumerable<Producto> ObtenerPorCategoria(string categoria)
        {
            return _context.Productos
                .Where(p => p.Activo && p.Categoria == categoria)
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public IEnumerable<Producto> Buscar(string termino, string categoria, string marca, string color, string talla, decimal? precioMax)
        {
            var query = _context.Productos.Where(p => p.Activo);

            if (!string.IsNullOrEmpty(termino))
                query = query.Where(p => p.Nombre.Contains(termino) || p.Marca.Contains(termino) || p.Descripcion.Contains(termino));

            if (!string.IsNullOrEmpty(categoria) && categoria != "Todos")
                query = query.Where(p => p.Categoria == categoria);

            if (!string.IsNullOrEmpty(marca) && marca != "Todas")
                query = query.Where(p => p.Marca == marca);

            if (!string.IsNullOrEmpty(color) && color != "Todos")
                query = query.Where(p => p.Colores.Contains(color));

            if (!string.IsNullOrEmpty(talla) && talla != "Todas")
                query = query.Where(p => p.Tallas.Contains(talla));

            if (precioMax.HasValue)
                query = query.Where(p => p.Precio <= precioMax.Value);

            return query.OrderBy(p => p.Precio).ToList();
        }

        public Producto ObtenerPorId(int id)
        {
            return _context.Productos.Find(id);
        }

        public void Agregar(Producto producto)
        {
            _context.Productos.Add(producto);
            _context.SaveChanges();
            _context.Inventario.Add(new Inventario
            {
                Producto = producto,
                StockActual = producto.Stock,
                StockMinimo = 5,
                UltimaActualizacion = DateTime.Now
            });
            _context.SaveChanges();
        }

        public void Actualizar(Producto producto)
        {
            var existing = _context.Productos.Find(producto.ProductoId);
            if (existing != null)
            {
                existing.Nombre = producto.Nombre;
                existing.Marca = producto.Marca;
                existing.Categoria = producto.Categoria;
                existing.Precio = producto.Precio;
                existing.Stock = producto.Stock;
                existing.Descripcion = producto.Descripcion;
                existing.Tallas = producto.Tallas;
                existing.Colores = producto.Colores;
                existing.Icono = producto.Icono;
                existing.Rating = producto.Rating;

                // Actualizar inventario
                var inv = _context.Inventario.FirstOrDefault(i => i.ProductoId == producto.ProductoId);
                if (inv != null)
                {
                    inv.StockActual = producto.Stock;
                    inv.UltimaActualizacion = DateTime.Now;
                }

                _context.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto != null)
            {
                producto.Activo = false; // Borrado lógico
                _context.SaveChanges();
            }
        }

        public void ActualizarStock(int productoId, int cantidad)
        {
            var producto = _context.Productos.Find(productoId);
            if (producto != null)
            {
                producto.Stock = Math.Max(0, producto.Stock - cantidad);
                var inv = _context.Inventario.FirstOrDefault(i => i.ProductoId == productoId);
                if (inv != null)
                {
                    inv.StockActual = producto.Stock;
                    inv.UltimaActualizacion = DateTime.Now;
                }
                _context.SaveChanges();
            }
        }

        public IEnumerable<string> ObtenerMarcas()
        {
            return _context.Productos.Where(p => p.Activo).Select(p => p.Marca).Distinct().OrderBy(m => m).ToList();
        }

        public IEnumerable<string> ObtenerColores()
        {
            var productos = _context.Productos.Where(p => p.Activo).Select(p => p.Colores).ToList();
            var colores = new System.Collections.Generic.HashSet<string>();
            foreach (var c in productos)
                if (!string.IsNullOrEmpty(c))
                    foreach (var col in c.Split(','))
                        colores.Add(col.Trim());
            return colores.OrderBy(c => c).ToList();
        }

        public IEnumerable<Producto> ObtenerBajoStock()
        {
            return _context.Productos.Where(p => p.Activo && p.Stock <= 5).OrderBy(p => p.Stock).ToList();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
