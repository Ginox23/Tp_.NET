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
            // Busca directamente sobre la tabla/DbSet base 'Usuarios' (TPH)
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == loginDto.NombreUsuario
                                       && u.Contrasena == loginDto.Contrasena);

            if (usuario == null)
                return null;

            // Mapea el nombre y el identificador específico según el tipo de entidad
            string nombreCompleto = usuario switch
            {
                Medico m => $"{m.NombreMedico} {m.ApellidoMedico}",
                Paciente p => $"{p.NombrePaciente} {p.ApellidoPaciente}",
                _ => usuario.NombreUsuario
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