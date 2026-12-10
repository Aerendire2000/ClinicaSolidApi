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
    public class MedicosController : ControllerBase
    {
        private readonly IMedicoRepositorio _medicos;

        public MedicosController(IMedicoRepositorio medicos)
        {
            _medicos = medicos;
        }

        // GET api/medicos
        [HttpGet]
        public async Task<ActionResult<List<MedicoDto>>> GetTodos()
        {
            var medicos = await _medicos.ObtenerTodosAsync();
            return Ok(medicos.Select(ConvertirADto));
        }

        // GET api/medicos/1
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MedicoDto>> GetPorId(int id)
        {
            var medico = await _medicos.ObtenerPorIdAsync(id);
            if (medico == null) return NotFound($"No existe el medico con Id {id}.");
            return Ok(ConvertirADto(medico));
        }

        private static MedicoDto ConvertirADto(Medico m) => new MedicoDto
        {
            Id = m.Id,
            NombreCompleto = $"{m.Nombre} {m.Apellidos}",
            NumeroColegiatura = m.NumeroColegiatura,
            Especialidad = m.Especialidad?.Nombre ?? "",
            CostoConsulta = m.Especialidad?.Costo ?? 0
        };
    }
}
