using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Interfaces
{
    public interface ITokenServicio
    {
        TokenDto GenerarToken(Usuario usuario);
    }
}
