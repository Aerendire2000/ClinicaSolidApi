using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaSolidApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // D - el controlador depende de interfaces, no del DbContext directamente
        private readonly IUsuarioRepositorio _usuarios;
        private readonly ITokenServicio _tokenServicio;

        public AuthController(IUsuarioRepositorio usuarios, ITokenServicio tokenServicio)
        {
            _usuarios = usuarios;
            _tokenServicio = tokenServicio;
        }

        // POST api/auth/registro
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            if (await _usuarios.ExisteEmailAsync(email))
                return BadRequest("El correo ya esta registrado.");

            if (!await _usuarios.ExisteRolAsync(dto.RolId))
                return BadRequest("El rol no existe.");

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RolId = dto.RolId
            };
            await _usuarios.AgregarAsync(usuario);

            return Ok(new { mensaje = "Usuario registrado correctamente." });
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<TokenDto>> Login([FromBody] LoginDto dto)
        {
            var usuario = await _usuarios.ObtenerPorEmailAsync(dto.Email.Trim().ToLower());

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Password, usuario.Password))
                return Unauthorized("Credenciales invalidas.");

            return Ok(_tokenServicio.GenerarToken(usuario));
        }
    }
}
