using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string DNI { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public List<Cita> Citas { get; set; } = new();
    }
}
