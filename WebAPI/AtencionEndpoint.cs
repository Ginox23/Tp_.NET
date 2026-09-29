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
            app.MapGet("/atenciones/paciente/{IdPaciente}",async (int IdPaciente, TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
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
                    NroMatricula = a.Medico.NroMatricula
                });
                return Results.Ok(dtos);
            });

            app.MapGet("/atenciones/medico/{nroMatricula}", async (
                string nroMatricula,
                TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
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
                    NroMatricula = a.Medico.NroMatricula
                });

                return Results.Ok(dtos);
            });

            app.MapGet("/atenciones", async (TurnosMedicosContext context) =>
            {
                var atenciones = await context.Atenciones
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
                    NroMatricula = a.Medico.NroMatricula
                });

                return Results.Ok(dtos);
            });

            app.MapPost("/atenciones", async ( CrearTurnoDTO dto, IAtencionService service) =>
            {
                try
                {
                    var turno = await service.AddAsync(dto);

                    return Results.Created(
                        $"/atenciones/{turno.IdAtencion}", turno);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new
                    {
                        message = ex.Message
                    });
                }
            });

        }
    }
}