using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicaSolidApi.Models
{
    // S - Responsabilidad unica: los modelos solo representan las tablas
    public class Especialidad
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Costo { get; set; }  // costo de la consulta

        public List<Medico> Medicos { get; set; } = new();
    }
}
