using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class RegistroEndpoints
    {
        public static void MapRegistroEndpoints(this WebApplication app)
        {
            app.MapPost("/api/auth/registro/paciente",
                async (
                    RegistrarPacienteDTO dto,
                    IRegistroService registroService) =>
                {
                    try
                    {
                        await registroService.RegistrarPacienteAsync(dto);

                        return Results.Ok(new
                        {
                            mensaje = "Registro de paciente realizado correctamente. Queda pendiente de aprobación."
                        });
                    }
                    catch (InvalidOperationException ex)
                    {
                        return Results.BadRequest(new
                        {
                            mensaje = ex.Message
                        });
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.BadRequest(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
            .AllowAnonymous();

            app.MapPost("/api/auth/registro/medico",
                async (
                    RegistrarMedicoDTO dto,
                    IRegistroService registroService) =>
                {
                    try
                    {
                        await registroService.RegistrarMedicoAsync(dto);

                        return Results.Ok(new
                        {
                            mensaje = "Registro de médico realizado correctamente. Queda pendiente de aprobación."
                        });
                    }
                    catch (InvalidOperationException ex)
                    {
                        return Results.BadRequest(new
                        {
                            mensaje = ex.Message
                        });
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.BadRequest(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
            .AllowAnonymous();
        }
    }
}
