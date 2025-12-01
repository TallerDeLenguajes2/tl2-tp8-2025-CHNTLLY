using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EspacioPresupuestos;
using EspacioAgregarProductoViewModel;
using EspacioViewModelPresupuesto;
// ASEGURATE DE QUE ESTOS USINGS APUNTEN A TUS INTERFACES Y SERVICIOS
using MVC.Interfaces;

namespace EspacioPresupuestosControllers
{
    public class PresupuestosController : Controller
    {
        // 1. AHORA USAMOS INTERFACES (Desacoplamiento)
        private readonly IPresupuestoRepository _presupuestoRepo;
        private readonly IProductoRepository _productoRepo;
        private readonly IAuthenticationService _authService;

        // 2. CONSTRUCTOR CON INYECCIÓN DE DEPENDENCIAS
        public PresupuestosController(IPresupuestoRepository presupuestoRepo, 
                                      IProductoRepository productoRepo, 
                                      IAuthenticationService authService)
        {
            _presupuestoRepo = presupuestoRepo;
            _productoRepo = productoRepo;
            _authService = authService;
        }

        // ---------------------------------------------------------
        // LECTURA: ACCESO PARA ADMIN Y CLIENTE
        // ---------------------------------------------------------

        [HttpGet]
        public IActionResult Index()
        {
            // A. Chequeo si está logueado
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");

            // B. Chequeo Permisos (Cualquiera de los dos puede entrar)
            if (!_authService.HasAccessLevel("Administrador") && !_authService.HasAccessLevel("Cliente"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            var presupuestos = _presupuestoRepo.GetPresupuestos();
            return View(presupuestos);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            
            if (!_authService.HasAccessLevel("Administrador") && !_authService.HasAccessLevel("Cliente"))
            {
                return RedirectToAction(nameof(AccesoDenegado));
            }

            var presupuestoCompleto = _presupuestoRepo.ObtenerPorId(id);

            if (presupuestoCompleto == null || presupuestoCompleto.IdPresupuesto == 0)
            {
                var cabecera = _presupuestoRepo.ObtenerPresupuesto(id);
                if (cabecera == null) return NotFound();
                return View("PresupuestoVacio", cabecera);
            }

            return View(presupuestoCompleto);
        }

        // ---------------------------------------------------------
        // ESCRITURA: ACCESO SOLO PARA ADMINISTRADOR
        // ---------------------------------------------------------

        [HttpGet]
        public IActionResult Create()
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            // SOLO ADMIN
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            return View();
        }

        [HttpPost]
        public IActionResult Create(PresupuestoViewModel modelo)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            if (modelo.FechaCreacion > DateTime.Now)
            {
                ModelState.AddModelError("FechaCreacion", "La fecha de creación no puede ser futura.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var presupuestoReal = new Presupuestos
            {
                NombreDestinatario = modelo.NombreDestinatario,
                FechaCreacion = modelo.FechaCreacion
            };

            _presupuestoRepo.CrearPresupuesto(presupuestoReal);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            var presupuesto = _presupuestoRepo.ObtenerPresupuesto(id);

            if (presupuesto == null) return NotFound();

            var modelo = new PresupuestoViewModel
            {
                IdPresupuesto = presupuesto.IdPresupuesto,
                NombreDestinatario = presupuesto.NombreDestinatario,
                FechaCreacion = presupuesto.FechaCreacion
            };

            return View(modelo);
        }

        [HttpPost]
        public IActionResult Edit(PresupuestoViewModel modelo)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            if (modelo.FechaCreacion > DateTime.Now)
            {
                ModelState.AddModelError("FechaCreacion", "La fecha no puede ser mayor a hoy.");
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var presupuestoAEditar = new Presupuestos
            {
                IdPresupuesto = modelo.IdPresupuesto,
                NombreDestinatario = modelo.NombreDestinatario,
                FechaCreacion = modelo.FechaCreacion
            };

            _presupuestoRepo.ModificarPresupuesto(modelo.IdPresupuesto, presupuestoAEditar);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            var presupuesto = _presupuestoRepo.ObtenerPresupuesto(id);
            if (presupuesto == null) return NotFound();
            return View(presupuesto);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int IdPresupuesto)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            _presupuestoRepo.EliminarPresupuesto(IdPresupuesto);
            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------
        // RELACIÓN MUCHOS A MUCHOS: SOLO ADMIN
        // ---------------------------------------------------------

        [HttpGet]
        public IActionResult AgregarProducto(int id)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            var productos = _productoRepo.GetProductos();
            var model = new AgregarProductoViewModel();
            model.IdPresupuesto = id;
            model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
            return View(model);
        }

        [HttpPost]
        public IActionResult AgregarProducto(AgregarProductoViewModel model)
        {
            if (!_authService.IsAuthenticated()) return RedirectToAction("Index", "Login");
            if (!_authService.HasAccessLevel("Administrador")) return RedirectToAction(nameof(AccesoDenegado));

            if (ModelState.IsValid)
            {
                _presupuestoRepo.AgregarPresupuesto(model.IdPresupuesto, model.IdProducto, model.Cantidad);
                return RedirectToAction("Details", new { id = model.IdPresupuesto });
            }

            var productos = _productoRepo.GetProductos();
            model.ListaProductos = new SelectList(productos, "IdProducto", "Descripcion");
            return View(model);
        }

        // ---------------------------------------------------------
        // PANTALLA DE ERROR DE PERMISOS
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            // Retorna la vista que creamos antes
            return View();
        }
    }
}