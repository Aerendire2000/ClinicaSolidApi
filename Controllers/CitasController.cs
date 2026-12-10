using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaSolidApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        // I - este controlador pide la interfaz de lectura y la de escritura por separado
        private readonly ICitaLecturaRepositorio _lectura;
        private readonly ICitaEscrituraRepositorio _escritura;
        private readonly ICitaServicio _citaServicio;

        public CitasController(ICitaLecturaRepositorio lectura, ICitaEscrituraRepositorio escritura,
            ICitaServicio citaServicio)
        {
            _lectura = lectura;
            _escritura = escritura;
            _citaServicio = citaServicio;
        }

        // GET api/citas   o   api/citas?estado=Pendiente
        [HttpGet]
        public async Task<ActionResult<List<CitaDto>>> GetTodas(string? estado)
        {
            var citas = await _lectura.ObtenerTodasAsync(estado);
            return Ok(citas.Select(CitaServicio.ConvertirADto));
        }

        // GET api/citas/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CitaDto>> GetPorId(int id)
        {
            var cita = await _lectura.ObtenerPorIdAsync(id);
            if (cita == null) return NotFound($"No existe la cita con Id {id}.");
            return Ok(CitaServicio.ConvertirADto(cita));
        }

        // POST api/citas
        [HttpPost]
        public async Task<ActionResult<CitaDto>> Agendar([FromBody] CrearCitaDto dto)
        {
            var (cita, error) = await _citaServicio.AgendarAsync(dto);
            if (error != null) return BadRequest(error);

            return CreatedAtAction(nameof(GetPorId), new { id = cita!.Id }, cita);
        }

        // PATCH api/citas/1/estado
        [HttpPatch("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto dto)
        {
            var error = await _citaServicio.CambiarEstadoAsync(id, dto.Estado);
            if (error == null) return NoContent();

            return error.StartsWith("No existe") ? NotFound(error) : BadRequest(error);
        }

        // GET api/citas/1/cobro?descuento=essalud
        [HttpGet("{id:int}/cobro")]
        public async Task<ActionResult<CobroDto>> Cobro(int id, string descuento = "ninguno")
        {
            var (cobro, error) = await _citaServicio.CalcularCobroAsync(id, descuento);
            if (error == null) return Ok(cobro);

            return error.StartsWith("No existe") ? NotFound(error) : BadRequest(error);
        }

        // DELETE api/citas/1  (solo el administrador)
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            bool eliminado = await _escritura.EliminarAsync(id);
            if (!eliminado) return NotFound($"No existe la cita con Id {id}.");
            return NoContent();
        }
    }
}
