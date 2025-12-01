using EspacioProductos; // Asegurate de que este using apunte a donde está tu clase Productos

namespace MVC.Interfaces // Reemplazá con tu namespace real
{
    public interface IProductoRepository
    {
        bool CrearProducto(Productos ProdInsertar);
        bool ModificarProducto(int idBuscar, Productos prodActualizar);
        List<Productos> GetProductos();
        Productos? ObtenerPorId(int idBuscar);
        bool EliminarProducto(int idBuscar);
    }
}