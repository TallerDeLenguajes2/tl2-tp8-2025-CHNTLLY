using System.ComponentModel.DataAnnotations;

namespace EspacioLoginViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El usuario es requerido.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string? ErrorMessage { get; set; } // Para mostrar "Usuario o clave incorrectos"
    }
}