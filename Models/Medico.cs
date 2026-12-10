using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.Models
{
    public class Medico
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string NumeroColegiatura { get; set; } = string.Empty;

        public int EspecialidadId { get; set; }
        public Especialidad? Especialidad { get; set; }

        public List<Cita> Citas { get; set; } = new();
    }
}
