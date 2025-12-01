using System.ComponentModel.DataAnnotations;

namespace EspacioViewModelProducto // O el namespace de tu proyecto
{
    public class ProductoViewModel
    {
        public int IdProducto { get; set; }

        [Display(Name = "Descripción del Producto")]
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(250, ErrorMessage = "La descripción es muy larga.")] // Validación de longitud
        public string? Descripcion { get; set; }

        [Display(Name = "Precio Unitario")]
        [Required(ErrorMessage = "El precio es obligatorio.")] // Validación requerida
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")] // Validación de rango positivo
        public decimal Precio { get; set; }
    }
}