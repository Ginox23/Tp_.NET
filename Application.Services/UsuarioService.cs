using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using DTOs;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly TurnosMedicosContext _context;

        public UsuarioService(TurnosMedicosContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UsuarioPendienteDTO>> GetPendientesAsync()
        {
            var usuarios = await _context.Usuarios
                .Where(u =>
                    !u.Activo &&
                    (u.Rol == "PACIENTE" || u.Rol == "MEDICO"))
                .ToListAsync();

            return usuarios.Select(u =>
            {
                string? dni = null;
                string? matricula = null;

                if (u is Paciente paciente)
                {
                    dni = paciente.DniPaciente;
                }
                else if (u is Medico medico)
                {
                    matricula = medico.NroMatricula;
                }

                return new UsuarioPendienteDTO
                {
                    IdUsuario = u.IdUsuario,
                    NombreUsuario = u.NombreUsuario,
                    Rol = u.Rol,
                    NombreCompleto = $"{u.Nombre} {u.Apellido}".Trim(),
                    Dni = dni,
                    NroMatricula = matricula
                };
            });
        }

        public async Task ActivarAsync(int idUsuario)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null)
            {
                throw new ArgumentException(
                    $"No existe un usuario con ID {idUsuario}.");
            }

            if (usuario.Rol == "ADMIN")
            {
                throw new InvalidOperationException(
                    "No se puede activar un administrador desde este proceso.");
            }

            if (usuario.Activo)
            {
                throw new InvalidOperationException(
                    "El usuario ya se encuentra activo.");
            }

            usuario.Activar();

            await _context.SaveChangesAsync();
        }

        public async Task RechazarAsync(int idUsuario)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

            if (usuario == null)
            {
                throw new ArgumentException(
                    $"No existe un usuario con ID {idUsuario}.");
            }

            if (usuario.Rol == "ADMIN")
            {
                throw new InvalidOperationException(
                    "No se puede rechazar un administrador.");
            }

            if (usuario.Activo)
            {
                throw new InvalidOperationException(
                    "Solo se pueden rechazar usuarios pendientes.");
            }

            _context.Usuarios.Remove(usuario);

            await _context.SaveChangesAsync();
        }
    }
}