using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        // aqui se guarda el hash de BCrypt, nunca la contraseña en texto plano
        [Required]
        public string Password { get; set; } = string.Empty;

        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;
    }
}
