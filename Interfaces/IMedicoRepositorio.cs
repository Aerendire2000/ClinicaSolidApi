using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Interfaces
{
    // los medicos en este proyecto solo se consultan
    public interface IMedicoRepositorio
    {
        Task<List<Medico>> ObtenerTodosAsync();
        Task<Medico?> ObtenerPorIdAsync(int id);
    }
}
