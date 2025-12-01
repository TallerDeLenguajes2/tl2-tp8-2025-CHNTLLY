using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EspacioAgregarProductoViewModel
{
    public class AgregarProductoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Producto a agregar")]
        [Required(ErrorMessage = "Debes seleccionar un producto.")]
        public int IdProducto { get; set; }

        [Display(Name = "Cantidad")]
        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int Cantidad { get; set; }

        public SelectList? ListaProductos { get; set; }
    }
}