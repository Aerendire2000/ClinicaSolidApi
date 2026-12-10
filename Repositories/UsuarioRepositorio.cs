using ClinicaSolidApi.Data;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolidApi.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ClinicaDbContext _context;

        public UsuarioRepositorio(ClinicaDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExisteEmailAsync(string email)
        {
            return await _context.Usuarios.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> ExisteRolAsync(int rolId)
        {
            return await _context.Roles.AnyAsync(r => r.Id == rolId);
        }

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            return await _context.Usuarios.Include(u => u.Rol)
                .AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AgregarAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
