using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StepStore.Models
{
    [Table("Pedidos")]
    public class Pedido
    {
        [Key]
        public int PedidoId { get; set; }

        [StringLength(30)]
        public string NumeroPedido { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        public DateTime FechaPedido { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";
        // Pendiente | En Preparación | Enviado | Entregado | Cancelado

        public decimal Total { get; set; }

        [StringLength(300)]
        [Display(Name = "Direccion de entrega")]
        public string DireccionEntrega { get; set; }

        [StringLength(100)]
        public string Ciudad { get; set; }

        [StringLength(100)]
        public string Departamento { get; set; }

        [StringLength(20)]
        [Display(Name = "Metodo de Pago")]
        public string MetodoPago { get; set; } = "Contra Entrega";

        [StringLength(100)]
        public string TransaccionId { get; set; }

        // Navegación
        public virtual Usuario Usuario { get; set; }
        public virtual ICollection<ItemPedido> Items { get; set; }
    }

    [Table("ItemsPedido")]
    public class ItemPedido
    {
        [Key]
        public int ItemPedidoId { get; set; }

        public int PedidoId { get; set; }

        public int ProductoId { get; set; }

        [Required]
        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        [StringLength(10)]
        public string Talla { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        // Navegación
        public virtual Pedido Pedido { get; set; }
        public virtual Producto Producto { get; set; }

        [NotMapped]
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }

    // Clase para items en sesión del carrito (no se persiste en BD)
    public class ItemCarrito
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public string Marca { get; set; }
        public string Icono { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public string TallaSeleccionada { get; set; }
        public string ColorSeleccionado { get; set; }
        public decimal Subtotal => Precio * Cantidad;
    }

    [Table("Inventario")]
    public class Inventario
    {
        [Key]
        public int InventarioId { get; set; }

        public int ProductoId { get; set; }

        public int StockActual { get; set; }
        public int StockMinimo { get; set; } = 5;

        public DateTime UltimaActualizacion { get; set; } = DateTime.Now;

        [NotMapped]
        public bool BajoStock => StockActual <= StockMinimo;

        // Navegación
        public virtual Producto Producto { get; set; }
    }
}
