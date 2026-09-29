using Data;
using DTOs;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly TurnosMedicosContext _context;

        public LoginService(TurnosMedicosContext context)
        {
            _context = context;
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

            return new UserSessionDto
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.Rol,
                NombreCompleto = nombreCompleto,
                IdentificadorEspecifico = identificador
            };
        }
    }
}