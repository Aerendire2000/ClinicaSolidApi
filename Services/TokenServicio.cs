using ClinicaSolidApi.DTOs;
using ClinicaSolidApi.Interfaces;
using ClinicaSolidApi.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClinicaSolidApi.Services
{
    // S - Responsabilidad unica: esta clase solo se encarga de crear el JWT,
    // asi el AuthController no tiene que saber como se arma el token
    public class TokenServicio : ITokenServicio
    {
        private readonly IConfiguration _configuration;

        public TokenServicio(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TokenDto GenerarToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expira = DateTime.UtcNow.AddHours(2);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expira,
                signingCredentials: creds);

            return new TokenDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Rol = usuario.Rol.Nombre,
                Expira = expira
            };
        }
    }
}
