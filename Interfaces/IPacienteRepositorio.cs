using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Interfaces
{
    public interface IPacienteRepositorio
    {
        Task<List<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteDniAsync(string dni, int? excluirId = null);
        Task<bool> TieneCitasAsync(int id);
        Task AgregarAsync(Paciente paciente);
        Task ActualizarAsync(Paciente paciente);
        Task EliminarAsync(Paciente paciente);
    }
}
