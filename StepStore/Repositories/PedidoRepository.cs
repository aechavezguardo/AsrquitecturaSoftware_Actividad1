using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using StepStore.Models;

namespace StepStore.Repositories
{
    public class PedidoRepository : IPedidoRepository, IDisposable
    {
        private readonly ApplicationDbContext _context;

        public PedidoRepository()
        {
            _context = new ApplicationDbContext();
        }

        public Pedido ObtenerPorId(int id)
        {
            return _context.Pedidos
                .Include(p => p.Items.Select(i => i.Producto))
                .Include(p => p.Usuario)
                .FirstOrDefault(p => p.PedidoId == id);
        }

        public IEnumerable<Pedido> ObtenerTodos()
        {
            return _context.Pedidos
                .Include(p => p.Items.Select(i => i.Producto))
                .Include(p => p.Usuario)
                .OrderByDescending(p => p.FechaPedido)
                .ToList();
        }

        public IEnumerable<Pedido> ObtenerPorUsuario(int usuarioId)
        {
            return _context.Pedidos
                .Include(p => p.Items.Select(i => i.Producto))
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaPedido)
                .ToList();
        }

        public Pedido Crear(Pedido pedido)
        {
            pedido.NumeroPedido = "ORD-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);
            pedido.FechaPedido = DateTime.Now;
            pedido.Estado = "Pendiente";
            _context.Pedidos.Add(pedido);
            _context.SaveChanges();
            return pedido;
        }

        public void ActualizarEstado(int pedidoId, string estado)
        {
            var pedido = _context.Pedidos.Find(pedidoId);
            if (pedido != null)
            {
                pedido.Estado = estado;
                _context.SaveChanges();
            }
        }

        public void Dispose() { _context?.Dispose(); }
    }
}
