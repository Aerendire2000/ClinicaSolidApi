using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Interfaces
{
    public interface IUsuarioRepositorio
    {
        Task<bool> ExisteEmailAsync(string email);
        Task<bool> ExisteRolAsync(int rolId);
        Task<Usuario?> ObtenerPorEmailAsync(string email);
        Task AgregarAsync(Usuario usuario);
    }
}
