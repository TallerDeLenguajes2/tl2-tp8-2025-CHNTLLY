using Microsoft.AspNetCore.Mvc;
using MVC.Interfaces; // Tu namespace de Interfaces
using EspacioLoginViewModel; // Tu namespace de ViewModels


public class LoginController : Controller
{
    private readonly IAuthenticationService _authService;

    // Inyectamos el servicio por constructor
    public LoginController(IAuthenticationService authService)
    {
        _authService = authService;
    }

    // GET: Login/Index
    [HttpGet]
    public IActionResult Index()
    {
        return View(new LoginViewModel());
    }

    // POST: Login/Login
    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        // 1. Validamos que los campos no estén vacíos
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        // 2. Intentamos loguear con el servicio
        if (_authService.Login(model.Username, model.Password))
        {
            // Si es exitoso, vamos al Home o a Productos
            return RedirectToAction("Index", "Home");
        }

        // 3. Si falla, mostramos error
        model.ErrorMessage = "Usuario o contraseña incorrectos.";
        return View("Index", model);
    }

    // GET: Login/Logout
    public IActionResult Logout()
    {
        _authService.Logout();
        return RedirectToAction("Index", "Login");
    }
}
