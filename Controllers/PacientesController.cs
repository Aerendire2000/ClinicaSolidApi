using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaSolidApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteRepositorio _pacientes;

        public PacientesController(IPacienteRepositorio pacientes)
        {
            _pacientes = pacientes;
        }

        // GET api/pacientes
        [HttpGet]
        public async Task<ActionResult<List<PacienteDto>>> GetTodos()
        {
            var pacientes = await _pacientes.ObtenerTodosAsync();
            return Ok(pacientes.Select(ConvertirADto));
        }

        // GET api/pacientes/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PacienteDto>> GetPorId(int id)
        {
            var paciente = await _pacientes.ObtenerPorIdAsync(id);
            if (paciente == null) return NotFound($"No existe el paciente con Id {id}.");
            return Ok(ConvertirADto(paciente));
        }

        // POST api/pacientes
        [HttpPost]
        public async Task<ActionResult<PacienteDto>> Crear([FromBody] GuardarPacienteDto dto)
        {
            if (await _pacientes.ExisteDniAsync(dto.DNI))
                return BadRequest($"Ya existe un paciente con el DNI {dto.DNI}.");

            var paciente = new Paciente
            {
                Nombre = dto.Nombre,
                DNI = dto.DNI,
                FechaRegistro = DateTime.Now
            };
            await _pacientes.AgregarAsync(paciente);

            return CreatedAtAction(nameof(GetPorId), new { id = paciente.Id }, ConvertirADto(paciente));
        }

        // PUT api/pacientes/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] GuardarPacienteDto dto)
        {
            var paciente = await _pacientes.ObtenerPorIdAsync(id);
            if (paciente == null) return NotFound($"No existe el paciente con Id {id}.");

            if (await _pacientes.ExisteDniAsync(dto.DNI, id))
                return BadRequest($"Ya existe otro paciente con el DNI {dto.DNI}.");

            paciente.Nombre = dto.Nombre;
            paciente.DNI = dto.DNI;
            await _pacientes.ActualizarAsync(paciente);

            return NoContent();
        }

        // DELETE api/pacientes/1  (solo el administrador)
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var paciente = await _pacientes.ObtenerPorIdAsync(id);
            if (paciente == null) return NotFound($"No existe el paciente con Id {id}.");

            if (await _pacientes.TieneCitasAsync(id))
                return BadRequest("No se puede eliminar, el paciente tiene citas registradas.");

            await _pacientes.EliminarAsync(paciente);
            return NoContent();
        }

        private static PacienteDto ConvertirADto(Paciente p) => new PacienteDto
        {
            Id = p.Id,
            Nombre = p.Nombre,
            DNI = p.DNI,
            FechaRegistro = p.FechaRegistro
        };
    }
}
