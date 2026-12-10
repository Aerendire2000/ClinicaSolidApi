using ClinicaSolidApi.Data;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolidApi.Repositories
{
    // una sola clase implementa las dos interfaces, pero cada controlador o servicio
    // pide solo la que necesita
    public class CitaRepositorio : ICitaLecturaRepositorio, ICitaEscrituraRepositorio
    {
        private readonly ClinicaDbContext _context;

        public CitaRepositorio(ClinicaDbContext context)
        {
            _context = context;
        }

        // ---------- lectura ----------
        public async Task<List<Cita>> ObtenerTodasAsync(string? estado)
        {
            var consulta = _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico).ThenInclude(m => m!.Especialidad)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(estado))
            {
                consulta = consulta.Where(c => c.Estado == estado);
            }

            return await consulta.OrderBy(c => c.FechaHora).ToListAsync();
        }

        public async Task<Cita?> ObtenerPorIdAsync(int id)
        {
            return await _context.Citas
                .Include(c => c.Paciente)
                .Include(c => c.Medico).ThenInclude(m => m!.Especialidad)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> MedicoOcupadoAsync(int medicoId, DateTime fechaHora)
        {
            return await _context.Citas.AnyAsync(c => c.MedicoId == medicoId
                                                   && c.FechaHora == fechaHora
                                                   && c.Estado != "Cancelado");
        }

        // ---------- escritura ----------
        public async Task AgregarAsync(Cita cita)
        {
            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CambiarEstadoAsync(int id, string estado)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null) return false;

            cita.Estado = estado;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null) return false;

            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
