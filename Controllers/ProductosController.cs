using Microsoft.AspNetCore.Mvc;
using EspacioProductos; // Tu namespace de Modelos
using MVC.Interfaces; // Tu namespace de Interfaces
using EspacioViewModelProducto; // Tu namespace de ViewModels

namespace EspacioProductosControllers
{
    public class ProductosController : Controller
    {
        // Usamos Interfaces para desacoplar (DI)
        private readonly IProductoRepository _repo;
        private readonly IAuthenticationService _authService;

        // Constructor con Inyección de Dependencias
        public ProductosController(IProductoRepository repo, IAuthenticationService authService)
        {
            _repo = repo;
            _authService = authService;
        }

        // ---------------------------------------------------------
        // TODAS LAS ACCIONES REQUIEREN SER ADMINISTRADOR
        // ---------------------------------------------------------

        [HttpGet]
        public IActionResult Index()
        {
            // 1. ¿Está logueado?
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            
            // 2. ¿Es Admin? (Si no es Admin, lo mandamos a pasear)
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");

            return View(_repo.GetProductos());
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");
            
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductoViewModel modelo)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");
            
            if (ModelState.IsValid)
            {
                var productoReal = new Productos
                {
                    Descripcion = modelo.Descripcion,
                    Precio = modelo.Precio
                };
                _repo.CrearProducto(productoReal);
                return RedirectToAction("Index");
            }
            return View(modelo);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");

            var producto = _repo.ObtenerPorId(id);
            
            if (producto == null) return NotFound();

            var model = new ProductoViewModel
            {
                IdProducto = producto.IdProducto,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(ProductoViewModel modelo)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");

            if (ModelState.IsValid)
            {
                var productoReal = new Productos
                {
                    IdProducto = modelo.IdProducto,
                    Descripcion = modelo.Descripcion,
                    Precio = modelo.Precio
                };

                _repo.ModificarProducto(modelo.IdProducto, productoReal);
                return RedirectToAction("Index");
            }

            return View(modelo);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");

            var producto = _repo.ObtenerPorId(id);
            if (producto == null) return NotFound();

            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int IdProducto)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction("AccesoDenegado", "Presupuestos");

            _repo.EliminarProducto(IdProducto);
            return RedirectToAction("Index");
        }
    }
}