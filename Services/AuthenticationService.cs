using MVC.Interfaces;
using Microsoft.AspNetCore.Http;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthenticationService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public bool Login(string username, string password)
    {
        var user = _userRepository.GetUser(username, password);
        if (user != null)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString("IsAuthenticated", "true");
            session.SetString("User", user.User);
            session.SetString("Rol", user.Rol);
            session.SetString("Nombre", user.Nombre);
            return true;
        }
        return false;
    }

    public void Logout()
    {
        _httpContextAccessor.HttpContext.Session.Clear();
    }

    public bool IsAuthenticated()
    {
        var session = _httpContextAccessor.HttpContext.Session;
        return session.GetString("IsAuthenticated") == "true";
    }

    public bool HasAccessLevel(string requiredAccessLevel)
    {
        var session = _httpContextAccessor.HttpContext.Session;
        var userRole = session.GetString("Rol");
        return userRole == requiredAccessLevel;
    }

    public string GetUserRole() => _httpContextAccessor.HttpContext.Session.GetString("Rol");
    public string GetUserName() => _httpContextAccessor.HttpContext.Session.GetString("Nombre");
}
