using ClinicaSolidApi.DTOs;

namespace ClinicaSolidApi.Interfaces
{
    public interface ICitaServicio
    {
        Task<(CitaDto? Cita, string? Error)> AgendarAsync(CrearCitaDto dto);
        Task<string?> CambiarEstadoAsync(int id, string estado);
        Task<(CobroDto? Cobro, string? Error)> CalcularCobroAsync(int citaId, string tipoDescuento);
    }
}
