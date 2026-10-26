using Application.Services;
using Data;
using DTOs;
using Microsoft.EntityFrameworkCore;

namespace WebAPI
{
    public static class AtencionEndPoints
    {
        public static void MapAtencionEndpoints(this WebApplication app)
        {
            app.MapGet("/atenciones/paciente/{IdPaciente}", async (int IdPaciente, TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
                    .AsNoTracking()
                    .Include(a => a.Paciente)
                    .Include(a => a.Medico)
                    .Where(a => a.IdPaciente == IdPaciente)
                    .OrderBy(a => a.FechaAtencion)
                    .ToListAsync();

                var dtos = atenciones.Select(a => new TurnoDTO
                {
                    IdAtencion = a.IdAtencion,
                    FechaAtencion = a.FechaAtencion,
                    HoraAtencion = a.HoraAtencion,
                    NroIngresoAtencion = a.NroIngresoAtencion,
                    NombrePaciente = a.Paciente.Nombre,
                    ApellidoPaciente = a.Paciente.Apellido,
                    DniPaciente = a.Paciente.DniPaciente,
                    NombreMedico = $"{a.Medico.Nombre} {a.Medico.Apellido}",
                    NroMatricula = a.Medico.NroMatricula,
                    Estado = a.Estado.ToString()
                });

                return Results.Ok(dtos);
            })
            .RequireAuthorization(policy => policy.RequireRole("PACIENTE", "ADMIN"))
            .WithName("GetAtencionesByPaciente")
            .WithOpenApi();

            app.MapPatch("/atenciones/{idAtencion}/confirmar", async (int idAtencion, IAtencionService atencionService) =>
            {
                try
                {
                    await atencionService.ConfirmarAsync(idAtencion);
                    return Results.Ok(new { mensaje = "La atención fue confirmada correctamente." });
                }
                catch (ArgumentException ex)
                {
                    return Results.NotFound(new { mensaje = ex.Message });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { mensaje = ex.Message });
                }
            })
            .RequireAuthorization(policy => policy.RequireRole("MEDICO", "ADMIN"))
            .WithName("ConfirmarAtencion")
            .WithOpenApi();

            app.MapPatch("/atenciones/{idAtencion}/cancelar", async (int idAtencion, IAtencionService atencionService) =>
            {
                try
                {
                    await atencionService.CancelarAsync(idAtencion);
                    return Results.Ok(new { mensaje = "La atención fue cancelada correctamente." });
                }
                catch (ArgumentException ex)
                {
                    return Results.NotFound(new { mensaje = ex.Message });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new { mensaje = ex.Message });
                }
            })
            .RequireAuthorization(policy => policy.RequireRole("MEDICO", "PACIENTE", "ADMIN"))
            .WithName("CancelarAtencion")
            .WithOpenApi();

            app.MapGet("/atenciones/medico/{nroMatricula}", async (string nroMatricula, TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
                    .AsNoTracking()
                    .Include(a => a.Paciente)
                    .Include(a => a.Medico)
                    .Where(a => a.Medico.NroMatricula == nroMatricula)
                    .OrderBy(a => a.FechaAtencion)
                    .ToListAsync();

                var dtos = atenciones.Select(a => new TurnoDTO
                {
                    IdAtencion = a.IdAtencion,
                    FechaAtencion = a.FechaAtencion,
                    HoraAtencion = a.HoraAtencion,
                    NroIngresoAtencion = a.NroIngresoAtencion,
                    NombrePaciente = a.Paciente.Nombre,
                    ApellidoPaciente = a.Paciente.Apellido,
                    DniPaciente = a.Paciente.DniPaciente,
                    NombreMedico = $"{a.Medico.Nombre} {a.Medico.Apellido}",
                    NroMatricula = a.Medico.NroMatricula,
                    Estado = a.Estado.ToString()
                });

                return Results.Ok(dtos);
            })
            .RequireAuthorization(policy => policy.RequireRole("MEDICO", "ADMIN"))
            .WithName("GetAtencionesByMedico")
            .WithOpenApi();

            app.MapGet("/atenciones", async (TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
                    .AsNoTracking()
                    .Include(a => a.Paciente)
                    .Include(a => a.Medico)
                    .OrderBy(a => a.FechaAtencion)
                    .ThenBy(a => a.HoraAtencion)
                    .ToListAsync();

                var dtos = atenciones.Select(a => new TurnoDTO
                {
                    IdAtencion = a.IdAtencion,
                    FechaAtencion = a.FechaAtencion,
                    HoraAtencion = a.HoraAtencion,
                    NroIngresoAtencion = a.NroIngresoAtencion,
                    NombrePaciente = a.Paciente.Nombre,
                    ApellidoPaciente = a.Paciente.Apellido,
                    DniPaciente = a.Paciente.DniPaciente,
                    NombreMedico = $"{a.Medico.Nombre} {a.Medico.Apellido}",
                    NroMatricula = a.Medico.NroMatricula,
                    Estado = a.Estado.ToString()
                });

                return Results.Ok(dtos);
            })
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithName("GetAllAtenciones")
            .WithOpenApi();

            app.MapPost("/atenciones", async (CrearTurnoDTO dto, IAtencionService service) =>
            {
                try
                {
                    var turno = await service.AddAsync(dto);
                    return Results.Created($"/atenciones/{turno.IdAtencion}", turno);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { message = ex.Message });
                }
            })
            .RequireAuthorization(policy => policy.RequireRole("PACIENTE", "ADMIN"))
            .WithName("AddAtencion")
            .WithOpenApi();
        }
    }
}
