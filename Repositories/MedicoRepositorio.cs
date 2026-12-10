using ClinicaSolidApi.Data;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolidApi.Repositories
{
    public class MedicoRepositorio : IMedicoRepositorio
    {
        private readonly ClinicaDbContext _context;

        public MedicoRepositorio(ClinicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Medico>> ObtenerTodosAsync()
        {
            return await _context.Medicos.Include(m => m.Especialidad).AsNoTracking().ToListAsync();
        }

        public async Task<Medico?> ObtenerPorIdAsync(int id)
        {
            return await _context.Medicos.Include(m => m.Especialidad)
                .AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        }
    }
}
