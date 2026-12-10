using ClinicaSolidApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolidApi.Data
{
    public class ClinicaDbContext : DbContext
    {
        public ClinicaDbContext(DbContextOptions<ClinicaDbContext> options) : base(options)
        {
        }

        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // el email y el DNI no se pueden repetir
            modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Paciente>().HasIndex(p => p.DNI).IsUnique();

            // si un medico o paciente tiene citas no se puede borrar
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Medico).WithMany(m => m.Citas)
                .HasForeignKey(c => c.MedicoId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente).WithMany(p => p.Citas)
                .HasForeignKey(c => c.PacienteId).OnDelete(DeleteBehavior.Restrict);

            // datos iniciales (los mismos del script ClinicaBootcamp.sql)
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Recepcionista" });

            modelBuilder.Entity<Especialidad>().HasData(
                new Especialidad { Id = 1, Nombre = "Cardiología", Descripcion = "Afecciones del corazón y del aparato circulatorio.", Costo = 150 },
                new Especialidad { Id = 2, Nombre = "Pediatría", Descripcion = "Atención médica de bebés, niños y adolescentes.", Costo = 90 },
                new Especialidad { Id = 3, Nombre = "Dermatología", Descripcion = "Enfermedades de la piel.", Costo = 110 },
                new Especialidad { Id = 4, Nombre = "Neurología", Descripcion = "Trastornos del sistema nervioso.", Costo = 180 });

            modelBuilder.Entity<Medico>().HasData(
                new Medico { Id = 1, Nombre = "Jorge", Apellidos = "Salas Mendoza", NumeroColegiatura = "CMP-12345", EspecialidadId = 1 },
                new Medico { Id = 2, Nombre = "Maria", Apellidos = "Vargas Llerena", NumeroColegiatura = "CMP-23456", EspecialidadId = 2 },
                new Medico { Id = 3, Nombre = "Luis", Apellidos = "Carpio Zegarra", NumeroColegiatura = "CMP-34567", EspecialidadId = 3 },
                new Medico { Id = 4, Nombre = "Elena", Apellidos = "Quispe Flores", NumeroColegiatura = "CMP-45678", EspecialidadId = 4 });

            modelBuilder.Entity<Paciente>().HasData(
                new Paciente { Id = 1, Nombre = "Ana Perez Gomez", DNI = "72345678", FechaRegistro = new DateTime(2026, 10, 1, 8, 30, 0) },
                new Paciente { Id = 2, Nombre = "Carlos Ruiz Torres", DNI = "73456789", FechaRegistro = new DateTime(2026, 10, 5, 10, 15, 0) },
                new Paciente { Id = 3, Nombre = "Lucia Fernandez Silva", DNI = "74567890", FechaRegistro = new DateTime(2026, 10, 10, 14, 20, 0) },
                new Paciente { Id = 4, Nombre = "Marcos Diaz", DNI = "75678901", FechaRegistro = new DateTime(2026, 10, 15, 9, 0, 0) });

            modelBuilder.Entity<Cita>().HasData(
                new Cita { Id = 1, FechaHora = new DateTime(2026, 10, 25, 9, 0, 0), Estado = "Pendiente", MedicoId = 1, PacienteId = 1 },
                new Cita { Id = 2, FechaHora = new DateTime(2026, 10, 25, 10, 30, 0), Estado = "Atendido", MedicoId = 2, PacienteId = 2 },
                new Cita { Id = 3, FechaHora = new DateTime(2026, 10, 26, 15, 0, 0), Estado = "Pendiente", MedicoId = 3, PacienteId = 3 },
                new Cita { Id = 4, FechaHora = new DateTime(2026, 10, 27, 11, 0, 0), Estado = "Cancelado", MedicoId = 4, PacienteId = 4 });
        }
    }
}
