using System.ComponentModel.DataAnnotations;

namespace EspacioViewModelPresupuesto
{
    public class PresupuestoViewModel
    {
        public int IdPresupuesto { get; set; }

        [Display(Name = "Nombre del Destinatario")]
        [Required(ErrorMessage = "El Nombre del Destinatario es obligatorio.")]
        [StringLength(250, ErrorMessage = "El nombre del destinatario es muy largo.")]
        public string? NombreDestinatario { get; set; }

        [Display(Name = "Fecha de Creacion")]
        [Required(ErrorMessage = "La Fecha de Creacion es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaCreacion { get; set; }
    }
}