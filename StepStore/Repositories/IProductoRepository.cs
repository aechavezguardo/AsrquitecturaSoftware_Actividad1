using System.Collections.Generic;
using StepStore.Models;

namespace StepStore.Repositories
{
    /// <summary>
    /// PATRÓN REPOSITORY: Interfaz que abstrae el acceso a datos de Producto.
    /// Permite cambiar la implementación (SQL Server, MongoDB, etc.) sin afectar los controladores.
    /// </summary>
    public interface IProductoRepository
    {
        IEnumerable<Producto> ObtenerTodos();
        IEnumerable<Producto> ObtenerPorCategoria(string categoria);
        IEnumerable<Producto> Buscar(string termino, string categoria, string marca, string color, string talla, decimal? precioMax);
        Producto ObtenerPorId(int id);
        void Agregar(Producto producto);
        void Actualizar(Producto producto);
        void Eliminar(int id);
        void ActualizarStock(int productoId, int cantidad);
        IEnumerable<string> ObtenerMarcas();
        IEnumerable<string> ObtenerColores();
        IEnumerable<Producto> ObtenerBajoStock();
    }
}
