using Application.Services;
using Data;
using Domain.Model;
using DTOs;
using Microsoft.EntityFrameworkCore;

namespace WebAPI
{
    public static class UsuarioEndpoints
    {
        public static void MapUsuarioEndpoints(this WebApplication app)
        {
            // GET /usuarios
            app.MapGet("/usuarios", async (string? rol, TurnosMedicosContext context) =>
            {
                var query = context.Usuarios.AsNoTracking().AsQueryable();
                if (!string.IsNullOrWhiteSpace(rol))
                {
                    query = query.Where(u => u.Rol == rol.Trim().ToUpper());
                }
                var usuarios = await query.ToListAsync();
                var dtos = usuarios.Select(u => MapearUsuarioDTO(u)).ToList();
                return Results.Ok(dtos);
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("GetAllUsuarios")
            .WithOpenApi();

            // GET /usuarios/{nombreUsuario}
            app.MapGet("/usuarios/{nombreUsuario}", async (string nombreUsuario, TurnosMedicosContext context) =>
            {
                var usuario = await context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == nombreUsuario.ToLower());
                if (usuario == null)
                {
                    return Results.NotFound(new { error = $"No se encontró ningún usuario con nombre '{nombreUsuario}'." });
                }

                return Results.Ok(MapearUsuarioDTO(usuario));
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("GetUsuarioByNombre")
            .WithOpenApi();

            app.MapGet("/usuarios/pendientes", async (IUsuarioService usuarioService) =>
            {
                var usuarios = await usuarioService.GetPendientesAsync();
                return Results.Ok(usuarios);
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("GetUsuariosPendientes")
            .WithOpenApi();

            app.MapDelete("/usuarios/{idUsuario}/rechazar", async (int idUsuario, IUsuarioService usuarioService) =>
            {
                try
                {
                    await usuarioService.RechazarAsync(idUsuario);
                    return Results.Ok(new { mensaje = "Registro rechazado correctamente." });
                }
                catch (ArgumentException ex)
                {
                    return Results.NotFound(new { error = ex.Message });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("RechazarUsuarioPendiente")
            .WithOpenApi();

            // PUT /usuarios/{nombreUsuario}/baja-logica
            app.MapPut("/usuarios/{nombreUsuario}/baja-logica", async (string nombreUsuario, TurnosMedicosContext context) =>
            {
                var usuario = await context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == nombreUsuario.ToLower());
                if (usuario == null)
                {
                    return Results.NotFound(new { error = $"No se encontró ningún usuario con nombre '{nombreUsuario}'." });
                }

                if (usuario.Rol.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
                {
                    return Results.BadRequest(new { error = "No se puede dar de baja a un usuario Administrador." });
                }

                usuario.Desactivar();
                await context.SaveChangesAsync();

                return Results.Ok(new { mensaje = $"El usuario '{usuario.NombreUsuario}' fue dado de baja lógica correctamente.", activo = false });
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("BajaLogicaUsuario")
            .WithOpenApi();

            // PUT /usuarios/{nombreUsuario}/activar
            app.MapPut("/usuarios/{nombreUsuario}/activar", async (string nombreUsuario, TurnosMedicosContext context) =>
            {
                var usuario = await context.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario.ToLower() == nombreUsuario.ToLower());
                if (usuario == null)
                {
                    return Results.NotFound(new { error = $"No se encontró ningún usuario con nombre '{nombreUsuario}'." });
                }

                usuario.Activar();
                await context.SaveChangesAsync();

                return Results.Ok(new { mensaje = $"El usuario '{usuario.NombreUsuario}' fue reactivado correctamente.", activo = true });
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("ActivarUsuario")
            .WithOpenApi();
        }

        private static UsuarioDTO MapearUsuarioDTO(Usuario usuario)
        {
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

            return new UsuarioDTO
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.Rol,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Telefono = usuario.Telefono,
                Activo = usuario.Activo,
                NombreCompleto = nombreCompleto,
                IdentificadorEspecifico = identificador
            };
        }
    }
}
