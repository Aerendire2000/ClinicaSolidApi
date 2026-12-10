using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.DTOs
{
    public class RegistroDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, EmailAddress(ErrorMessage = "El correo no es valido.")]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Password { get; set; } = string.Empty;

        // 1 = Administrador, 2 = Recepcionista
        [Required]
        public int RolId { get; set; }
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class TokenDto
    {
        public string Token { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
    }
}
