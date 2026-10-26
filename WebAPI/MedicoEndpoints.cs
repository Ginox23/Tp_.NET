using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class MedicoEndpoints
    {
        public static void MapMedicoEndpoints(this WebApplication app)
        {
            app.MapGet("/medicos/{nroMatricula}", async (string nroMatricula, IMedicoService medicoService) =>
            {
                MedicoDTO? dto = await medicoService.GetAsync(nroMatricula);

                if (dto == null)
                {
                    return Results.NotFound();
                }

                return Results.Ok(dto);
            })
            .WithName("GetMedico")
            .Produces<MedicoDTO>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();

            app.MapGet("/medicos", async (IMedicoService medicoService) =>
            {
                var dtos = await medicoService.GetAllAsync();

                return Results.Ok(dtos);
            })
            .WithName("GetAllMedicos")
            .Produces<List<MedicoDTO>>(StatusCodes.Status200OK)
            .WithOpenApi();

            app.MapPost("/medicos", async (CreateMedicoDTO dto, IMedicoService medicoService) => {
                try
                {
                    MedicoDTO medicoDTO = await medicoService.AddAsync(dto);
                    return Results.Created($"/medicos/{medicoDTO.NroMatricula}", medicoDTO);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("AddMedico")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces<MedicoDTO>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();

            app.MapPut("/medicos/{nroMatricula}", async (string nroMatricula, MedicoDTO dto, IMedicoService medicoService) =>
            {
                try
                {
                    dto.NroMatricula = nroMatricula;

                    var found = await medicoService.UpdateAsync(dto);
                    if (!found)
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
            .WithName("UpdateMedico")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest)
            .WithOpenApi();

            app.MapDelete("/medicos/{nroMatricula}", async (string nroMatricula, IMedicoService medicoService) =>
            {
                var deleted = await medicoService.DeleteAsync(nroMatricula);

                if (!deleted)
                {
                    return Results.NotFound();
                }

                return Results.NoContent();
            })
            .WithName("DeleteMedico")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .WithOpenApi();

            app.MapGet("/medicos/criteria", async (string texto, IMedicoService medicoService) =>
            {
                try
                {
                    var criteria = new MedicoCriteriaDTO { Texto = texto };
                    var medicos = await medicoService.GetByCriteriaAsync(criteria);
                    return Results.Ok(medicos);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .WithName("GetMedicosByCriteria")
            .WithOpenApi();
        }
    }
}
