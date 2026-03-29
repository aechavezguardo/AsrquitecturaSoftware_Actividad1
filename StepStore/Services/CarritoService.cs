using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using StepStore.Models;

namespace StepStore.Services
{
    /// <summary>
    /// Servicio de carrito. Persiste items en Session (HttpSessionState).
    /// En producción escalar a Redis o base de datos.
    /// </summary>
    public class CarritoService
    {
        private const string SESSION_KEY = "StepStore_Carrito";
        private readonly HttpSessionStateBase _session;

        public CarritoService(HttpSessionStateBase session)
        {
            _session = session;
        }

        public List<ItemCarrito> ObtenerItems()
        {
            var json = _session[SESSION_KEY] as string;
            if (string.IsNullOrEmpty(json))
                return new List<ItemCarrito>();
            return JsonConvert.DeserializeObject<List<ItemCarrito>>(json) ?? new List<ItemCarrito>();
        }

        public void Agregar(Producto producto, int cantidad, string talla, string color)
        {
            var items = ObtenerItems();
            var existente = items.FirstOrDefault(i =>
                i.ProductoId == producto.ProductoId &&
                i.TallaSeleccionada == talla &&
                i.ColorSeleccionado == color);

            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                items.Add(new ItemCarrito
                {
                    ProductoId = producto.ProductoId,
                    NombreProducto = producto.Nombre,
                    Marca = producto.Marca,
                    Icono = producto.Icono,
                    Precio = producto.Precio,
                    Cantidad = cantidad,
                    TallaSeleccionada = talla,
                    ColorSeleccionado = color
                });
            }
            Guardar(items);
        }

        public void ActualizarCantidad(int productoId, string talla, string color, int cantidad)
        {
            var items = ObtenerItems();
            var item = items.FirstOrDefault(i =>
                i.ProductoId == productoId &&
                i.TallaSeleccionada == talla &&
                i.ColorSeleccionado == color);

            if (item != null)
            {
                if (cantidad <= 0)
                    items.Remove(item);
                else
                    item.Cantidad = cantidad;
            }
            Guardar(items);
        }

        public void Eliminar(int productoId, string talla, string color)
        {
            var items = ObtenerItems();
            items.RemoveAll(i =>
                i.ProductoId == productoId &&
                i.TallaSeleccionada == talla &&
                i.ColorSeleccionado == color);
            Guardar(items);
        }

        public void Vaciar()
        {
            _session.Remove(SESSION_KEY);
        }

        public int TotalItems()
        {
            return ObtenerItems().Sum(i => i.Cantidad);
        }

        public decimal TotalPrecio()
        {
            return ObtenerItems().Sum(i => i.Subtotal);
        }

        private void Guardar(List<ItemCarrito> items)
        {
            _session[SESSION_KEY] = JsonConvert.SerializeObject(items);
        }
    }
}
