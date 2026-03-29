using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using StepStore.Models;

namespace StepStore.ViewModels
{
    // =============================================
    // VIEWMODELS - Capa de presentación desacoplada
    // =============================================

    public class LoginViewModel
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        public bool Recordarme { get; set; }
        public string ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Mínimo 3 caracteres")]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mínimo 6 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirma tu contraseña")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        [Display(Name = "Confirmar Contraseña")]
        public string ConfirmarPassword { get; set; }
    }

    public class CatalogoViewModel
    {
        public IEnumerable<Producto> Productos { get; set; }
        public IEnumerable<string> Marcas { get; set; }
        public IEnumerable<string> Colores { get; set; }
        // Filtros activos
        public string Busqueda { get; set; }
        public string Categoria { get; set; }
        public string Marca { get; set; }
        public string Color { get; set; }
        public string Talla { get; set; }
        public decimal? PrecioMax { get; set; }
    }

    public class ProductoViewModel
    {
        public Producto Producto { get; set; }
        public string TallaSeleccionada { get; set; }
        public string ColorSeleccionado { get; set; }
        public int Cantidad { get; set; } = 1;
    }

    public class CarritoViewModel
    {
        public List<ItemCarrito> Items { get; set; }
        public decimal Total { get; set; }
        public int TotalItems { get; set; }
    }

    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "La direccion es requerida")]
        [StringLength(300)]
        [Display(Name = "Direccion de entrega")]
        public string DireccionEntrega { get; set; }

        [Required(ErrorMessage = "La ciudad es requerida")]
        [StringLength(100)]
        [Display(Name = "Ciudad")]
        public string Ciudad { get; set; }

        [Required(ErrorMessage = "El departamento es requerido")]
        [StringLength(100)]
        [Display(Name = "Departamento")]
        public string Departamento { get; set; }

        [StringLength(20)]
        [Display(Name = "Codigo Postal")]
        public string CodigoPostal { get; set; }

        public string MetodoPago { get; set; } = "contraentrega";
        public List<ItemCarrito> Items { get; set; }
        public decimal Total { get; set; }
    }

    public class ConfirmacionViewModel
    {
        public Pedido Pedido { get; set; }
        public string Mensaje { get; set; }
    }

    public class AdminProductoViewModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(200)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La marca es requerida")]
        [StringLength(100)]
        [Display(Name = "Marca")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "La categoria es requerida")]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(1000, 10000000)]
        [Display(Name = "Precio (COP)")]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 9999)]
        [Display(Name = "Stock")]
        public int Stock { get; set; }

        [StringLength(500)]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [Display(Name = "Tallas (separadas por coma)")]
        public string Tallas { get; set; }

        [Display(Name = "Colores (separados por coma)")]
        public string Colores { get; set; }

        [Display(Name = "Icono")]
        public string Icono { get; set; } = "";

        [Range(1.0, 5.0)]
        public decimal Rating { get; set; } = 4.5m;
    }

    public class AdminDashboardViewModel
    {
        public int TotalProductos { get; set; }
        public int TotalPedidos { get; set; }
        public decimal TotalIngresos { get; set; }
        public int TotalUsuarios { get; set; }
        public int PedidosPendientes { get; set; }
        public IEnumerable<Pedido> UltimosPedidos { get; set; }
        public IEnumerable<Producto> ProductosBajoStock { get; set; }
    }
}
