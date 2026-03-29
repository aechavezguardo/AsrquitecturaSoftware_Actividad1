using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StepStore.Models
{
    [Table("Productos")]
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(200)]
        [Display(Name = "Nombre del Producto")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La marca es requerida")]
        [StringLength(100)]
        public string Marca { get; set; }

        [Required(ErrorMessage = "La categoria es requerida")]
        [StringLength(50)]
        [Display(Name = "Categoria")]
        public string Categoria { get; set; } // Deportivos | Casuales | Formales

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(1000, 10000000, ErrorMessage = "El precio debe ser mayor a 0")]
        [Display(Name = "Precio (COP)")]
        public decimal Precio { get; set; }

        [Required]
        [Display(Name = "Stock Disponible")]
        [Range(0, 9999)]
        public int Stock { get; set; }

        [StringLength(500)]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [StringLength(200)]
        [Display(Name = "Tallas disponibles (separadas por coma)")]
        public string Tallas { get; set; } // "38,39,40,41,42"

        [StringLength(200)]
        [Display(Name = "Colores disponibles (separados por coma)")]
        public string Colores { get; set; } // "Negro,Blanco,Rojo"

        [StringLength(10)]
        [Display(Name = "Ícono/Emoji")]
        public string Icono { get; set; } = "";

        [Range(1, 5)]
        public decimal Rating { get; set; } = 4.5m;

        public bool Activo { get; set; } = true;

        // Helper para obtener lista de tallas
        [NotMapped]
        public List<string> ListaTallas =>
            string.IsNullOrEmpty(Tallas) ? new List<string>() :
            new List<string>(Tallas.Split(','));

        // Helper para obtener lista de colores
        [NotMapped]
        public List<string> ListaColores =>
            string.IsNullOrEmpty(Colores) ? new List<string>() :
            new List<string>(Colores.Split(','));

        // Navegación
        public virtual Inventario Inventario { get; set; }
        public virtual ICollection<ItemPedido> ItemsPedido { get; set; }
    }
}
