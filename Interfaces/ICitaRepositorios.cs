using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Interfaces
{
    // I - Segregacion de interfaces: separamos lectura y escritura de citas
    // asi el que solo necesita leer (por ejemplo un reporte) no depende de metodos de escritura

    public interface ICitaLecturaRepositorio
    {
        Task<List<Cita>> ObtenerTodasAsync(string? estado);
        Task<Cita?> ObtenerPorIdAsync(int id);
        Task<bool> MedicoOcupadoAsync(int medicoId, DateTime fechaHora);
    }

    public interface ICitaEscrituraRepositorio
    {
        Task AgregarAsync(Cita cita);
        Task<bool> CambiarEstadoAsync(int id, string estado);
        Task<bool> EliminarAsync(int id);
    }
}
