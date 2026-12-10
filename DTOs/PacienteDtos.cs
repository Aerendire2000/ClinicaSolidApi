using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.DTOs
{
    public class PacienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }

    // se usa para crear y para actualizar
    public class GuardarPacienteDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(8, MinimumLength = 8, ErrorMessage = "El DNI debe tener 8 digitos.")]
        public string DNI { get; set; } = string.Empty;
    }
}
