using Data;
using DTOs;
using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly TurnosMedicosContext _context;
        private readonly IConfiguration _configuration;

        public LoginService(TurnosMedicosContext context,IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<UserSessionDto?> LoginAsync(LoginDto loginDto)
        {
            // Buscar solo por nombre de usuario (ya no comparamos contraseña en SQL)
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == loginDto.NombreUsuario);
            // Verificar hash + estado activo
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDto.Contrasena, usuario.Contrasena))
                return null;
            if (!usuario.Activo)
                return null;

            // Mapea el nombre y el identificador específico según el tipo de entidad
            string nombreCompleto = usuario switch
            {
                Administrador _ => "Administrador del Sistema",
                _ => string.IsNullOrWhiteSpace($"{usuario.Nombre} {usuario.Apellido}".Trim()) ? usuario.NombreUsuario : $"{usuario.Nombre} {usuario.Apellido}".Trim()
            };

            string? identificador = usuario switch
            {
                Medico m => m.NroMatricula,
                Paciente p => p.DniPaciente,
                _ => null
            };
            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("No se configuró Jwt:Key.");

            var jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("No se configuró Jwt:Issuer.");

            var jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("No se configuró Jwt:Audience.");

            var expirationMinutes = int.Parse(
                _configuration["Jwt:ExpirationMinutes"] ?? "60");

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                    new Claim(ClaimTypes.Role, usuario.Rol)
                };

            if (!string.IsNullOrWhiteSpace(identificador))
            {
                claims.Add(
                    new Claim("IdentificadorEspecifico", identificador));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials);

            string tokenString = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return new UserSessionDto
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.Rol,
                NombreCompleto = nombreCompleto,
                IdentificadorEspecifico = identificador,
                Token = tokenString
            };
        }
    }
}