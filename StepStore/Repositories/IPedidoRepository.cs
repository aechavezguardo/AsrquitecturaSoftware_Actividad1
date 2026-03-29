using System.Collections.Generic;
using StepStore.Models;

namespace StepStore.Repositories
{
    /// <summary>
    /// PATRÓN REPOSITORY: Interfaz de acceso a datos de Pedido.
    /// </summary>
    public interface IPedidoRepository
    {
        Pedido ObtenerPorId(int id);
        IEnumerable<Pedido> ObtenerTodos();
        IEnumerable<Pedido> ObtenerPorUsuario(int usuarioId);
        Pedido Crear(Pedido pedido);
        void ActualizarEstado(int pedidoId, string estado);
    }
}
