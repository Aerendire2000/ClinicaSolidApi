using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.Models
{
    public class Cita
    {
        public int Id { get; set; }

        public DateTime FechaHora { get; set; }

        [Required, MaxLength(50)]
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Atendido, Cancelado

        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }
    }
}
