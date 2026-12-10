using ClinicaSolidApi.Data;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolidApi.Repositories
{
    public class PacienteRepositorio : IPacienteRepositorio
    {
        private readonly ClinicaDbContext _context;

        public PacienteRepositorio(ClinicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<Paciente>> ObtenerTodosAsync()
        {
            return await _context.Pacientes.AsNoTracking().OrderBy(p => p.Nombre).ToListAsync();
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }

        public async Task<bool> ExisteDniAsync(string dni, int? excluirId = null)
        {
            return await _context.Pacientes.AnyAsync(p => p.DNI == dni && p.Id != excluirId);
        }

        public async Task<bool> TieneCitasAsync(int id)
        {
            return await _context.Citas.AnyAsync(c => c.PacienteId == id);
        }

        public async Task AgregarAsync(Paciente paciente)
        {
            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Paciente paciente)
        {
            _context.Pacientes.Update(paciente);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(Paciente paciente)
        {
            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();
        }
    }
}
