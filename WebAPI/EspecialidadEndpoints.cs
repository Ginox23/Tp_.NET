using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI
{
    public static class EspecialidadEndpoints
    {
        public static void MapEspecialidadEndpoints(this WebApplication app)
        {
            // GET por ID
            app.MapGet("/especialidades/{id}", async (int id, IEspecialidadService especialidadService) =>
            {
                EspecialidadDTO? dto = await especialidadService.GetAsync(id);

                if (dto == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(dto);
            })
            .WithName("GetEspecialidad")
            .Produces<EspecialidadDTO>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();

            // GET todos
            app.MapGet("/especialidades", async ([FromServices] IEspecialidadService especialidadService) =>
            {
                var dtos = await especialidadService.GetAllAsync();

                return Results.Ok(dtos);
            })
            .WithName("GetAllEspecialidades")
            .Produces<List<EspecialidadDTO>>(StatusCodes.Status200OK)
            .WithOpenApi();

            // POST
            app.MapPost("/especialidades", async (CreateEspecialidadDTO dto, IEspecialidadService especialidadService) =>
            {
                try
                {
                    EspecialidadDTO especialidadDTO = await especialidadService.AddAsync(dto);

                    return Results.Created(
                        $"/especialidades/{especialidadDTO.IdEspecialidad}",
                        especialidadDTO);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("AddEspecialidad")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces<EspecialidadDTO>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();

            // PUT
            app.MapPut("/especialidades/{id}", async (int id, EspecialidadDTO dto, IEspecialidadService especialidadService) =>
            {
                dto.IdEspecialidad = id;
                try
                {
                    var actualizado = await especialidadService.UpdateAsync(dto);

                    if (!actualizado)
                    {
                        return Results.NotFound();
                    }

                    return Results.NoContent();
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("UpdateEspecialidad")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();

            // DELETE
            app.MapDelete("/especialidades/{id}", async (int id, IEspecialidadService especialidadService) =>
            {
                var deleted = await especialidadService.DeleteAsync(id);

                if (!deleted)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            })
            .WithName("DeleteEspecialidad")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();
        }
    }
}
