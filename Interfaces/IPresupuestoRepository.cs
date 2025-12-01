using EspacioPresupuestos; // Ajustar namespace
using System.Collections.Generic;

namespace MVC.Interfaces
{
    public interface IPresupuestoRepository
    {
        bool CrearPresupuesto(Presupuestos PresupInsertar);
        List<Presupuestos> GetPresupuestos();
        Presupuestos ObtenerPorId(int idBuscar);     // El que trae detalles (Inner Join)
        Presupuestos ObtenerPresupuesto(int id);     // El simple (Solo cabecera)
        bool ModificarPresupuesto(int idBuscar, Presupuestos presupuestoActualizar);
        bool AgregarPresupuesto(int idBuscar, int idProducto, int Cantidad); // Agregar Detalle
        bool EliminarPresupuesto(int idBuscar);
    }
}