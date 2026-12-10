using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;

namespace ClinicaSolidApi.Services
{
    // S - Responsabilidad unica: aqui van las reglas de negocio de las citas,
    // el controlador solo recibe la peticion y devuelve la respuesta
    // D - Inversion de dependencias: recibe interfaces por el constructor, no clases concretas
    // O - Open/Close: los descuentos llegan como una lista de IDescuento,
    // para agregar uno nuevo solo se crea la clase y se registra en Program.cs, esta clase no se toca
    public class CitaServicio : ICitaServicio
    {
        private readonly ICitaLecturaRepositorio _lectura;
        private readonly ICitaEscrituraRepositorio _escritura;
        private readonly IMedicoRepositorio _medicos;
        private readonly IPacienteRepositorio _pacientes;
        private readonly IEnumerable<IDescuento> _descuentos;

        private static readonly string[] EstadosValidos = { "Pendiente", "Atendido", "Cancelado" };

        public CitaServicio(ICitaLecturaRepositorio lectura, ICitaEscrituraRepositorio escritura,
            IMedicoRepositorio medicos, IPacienteRepositorio pacientes, IEnumerable<IDescuento> descuentos)
        {
            _lectura = lectura;
            _escritura = escritura;
            _medicos = medicos;
            _pacientes = pacientes;
            _descuentos = descuentos;
        }

        public async Task<(CitaDto? Cita, string? Error)> AgendarAsync(CrearCitaDto dto)
        {
            if (dto.FechaHora <= DateTime.Now)
                return (null, "La cita debe ser en una fecha futura.");

            if (await _medicos.ObtenerPorIdAsync(dto.MedicoId) == null)
                return (null, $"No existe el medico con Id {dto.MedicoId}.");

            if (await _pacientes.ObtenerPorIdAsync(dto.PacienteId) == null)
                return (null, $"No existe el paciente con Id {dto.PacienteId}.");

            if (await _lectura.MedicoOcupadoAsync(dto.MedicoId, dto.FechaHora))
                return (null, "El medico ya tiene una cita en esa fecha y hora.");

            var cita = new Cita
            {
                FechaHora = dto.FechaHora,
                MedicoId = dto.MedicoId,
                PacienteId = dto.PacienteId,
                Estado = "Pendiente"
            };
            await _escritura.AgregarAsync(cita);

            var creada = await _lectura.ObtenerPorIdAsync(cita.Id);
            return (ConvertirADto(creada!), null);
        }

        public async Task<string?> CambiarEstadoAsync(int id, string estado)
        {
            var estadoValido = EstadosValidos.FirstOrDefault(e => e.Equals(estado, StringComparison.OrdinalIgnoreCase));
            if (estadoValido == null)
                return "Estado no valido. Use: Pendiente, Atendido o Cancelado.";

            bool actualizado = await _escritura.CambiarEstadoAsync(id, estadoValido);
            return actualizado ? null : $"No existe la cita con Id {id}.";
        }

        public async Task<(CobroDto? Cobro, string? Error)> CalcularCobroAsync(int citaId, string tipoDescuento)
        {
            var cita = await _lectura.ObtenerPorIdAsync(citaId);
            if (cita == null)
                return (null, $"No existe la cita con Id {citaId}.");

            if (cita.Estado == "Cancelado")
                return (null, "La cita esta cancelada, no se cobra.");

            var descuento = _descuentos.FirstOrDefault(d => d.Tipo.Equals(tipoDescuento, StringComparison.OrdinalIgnoreCase));
            if (descuento == null)
            {
                var tipos = string.Join(", ", _descuentos.Select(d => d.Tipo));
                return (null, $"Tipo de descuento no valido. Use: {tipos}");
            }

            decimal costo = cita.Medico!.Especialidad!.Costo;

            var cobro = new CobroDto
            {
                CitaId = cita.Id,
                Paciente = cita.Paciente!.Nombre,
                Especialidad = cita.Medico.Especialidad.Nombre,
                CostoConsulta = costo,
                Descuento = descuento.Tipo,
                TotalPagar = Math.Round(descuento.AplicarDescuento(costo), 2)
            };
            return (cobro, null);
        }

        public static CitaDto ConvertirADto(Cita c)
        {
            return new CitaDto
            {
                Id = c.Id,
                FechaHora = c.FechaHora,
                Estado = c.Estado,
                Paciente = c.Paciente?.Nombre ?? "",
                Medico = $"{c.Medico?.Nombre} {c.Medico?.Apellidos}",
                Especialidad = c.Medico?.Especialidad?.Nombre ?? "",
                Costo = c.Medico?.Especialidad?.Costo ?? 0
            };
        }
    }
}
