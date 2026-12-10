using System.ComponentModel.DataAnnotations;

namespace ClinicaSolidApi.DTOs
{
    public class CitaDto
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Paciente { get; set; } = string.Empty;
        public string Medico { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public decimal Costo { get; set; }
    }

    public class CrearCitaDto
    {
        [Required]
        public DateTime FechaHora { get; set; }

        [Required]
        public int MedicoId { get; set; }

        [Required]
        public int PacienteId { get; set; }
    }

    public class CambiarEstadoDto
    {
        [Required]
        public string Estado { get; set; } = string.Empty; // Pendiente, Atendido, Cancelado
    }

    public class CobroDto
    {
        public int CitaId { get; set; }
        public string Paciente { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public decimal CostoConsulta { get; set; }
        public string Descuento { get; set; } = string.Empty;
        public decimal TotalPagar { get; set; }
    }
}
