namespace ClinicaSolidApi.DTOs
{
    public class MedicoDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string NumeroColegiatura { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public decimal CostoConsulta { get; set; }
    }
}
