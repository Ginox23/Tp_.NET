using Application.Services;
using DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI
{
    public static class DetalleAtencionEndPoints
    {
        public static void MapDetalleAtencionEndpoints(
            this WebApplication app)
        {
            app.MapPost(
                "/atenciones/{idAtencion}/detalles",
                async (
                    int idAtencion,
                    DetalleAtencionDTO dto,
                    IDetalleAtencionService service) =>
                {
                    try
                    {
                        var detalle = await service.AddAsync(
                            idAtencion,
                            dto.Descripcion,
                            dto.Cantidad,
                            dto.PrecioUnitario);

                        return Results.Ok(detalle);
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.BadRequest(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
                .RequireAuthorization(policy =>
                    policy.RequireRole("ADMIN"))
                .WithName("AgregarDetalleAtencion")
                .WithOpenApi();


            app.MapGet(
                "/atenciones/{idAtencion}/detalles",
                async (
                    int idAtencion,
                    IDetalleAtencionService service) =>
                {
                    try
                    {
                        var detalles =
                            await service.GetByAtencionAsync(
                                idAtencion);

                        return Results.Ok(detalles);
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.NotFound(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
                .RequireAuthorization(policy =>
                    policy.RequireRole("ADMIN"))
                .WithName("ObtenerDetallesAtencion")
                .WithOpenApi();


            app.MapGet(
                "/detalles/{idDetalleAtencion}",
                async (
                    int idDetalleAtencion,
                    IDetalleAtencionService service) =>
                {
                    var detalle =
                        await service.GetAsync(idDetalleAtencion);

                    if (detalle == null)
                    {
                        return Results.NotFound(new
                        {
                            mensaje = "El detalle indicado no existe."
                        });
                    }

                    return Results.Ok(detalle);
                })
                .RequireAuthorization(policy =>
                    policy.RequireRole("ADMIN"))
                .WithName("ObtenerDetalleAtencion")
                .WithOpenApi();


            app.MapPut(
                "/detalles/{idDetalleAtencion}",
                async (
                    int idDetalleAtencion,
                    DetalleAtencionDTO dto,
                    IDetalleAtencionService service) =>
                {
                    try
                    {
                        await service.UpdateAsync(
                            idDetalleAtencion,
                            dto.Descripcion,
                            dto.Cantidad,
                            dto.PrecioUnitario);

                        return Results.Ok(new
                        {
                            mensaje =
                                "El detalle fue actualizado correctamente."
                        });
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.NotFound(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
                .RequireAuthorization(policy =>
                    policy.RequireRole("ADMIN"))
                .WithName("ActualizarDetalleAtencion")
                .WithOpenApi();


            app.MapDelete(
                "/detalles/{idDetalleAtencion}",
                async (
                    int idDetalleAtencion,
                    IDetalleAtencionService service) =>
                {
                    try
                    {
                        await service.DeleteAsync(
                            idDetalleAtencion);

                        return Results.Ok(new
                        {
                            mensaje =
                                "El detalle fue eliminado correctamente."
                        });
                    }
                    catch (ArgumentException ex)
                    {
                        return Results.NotFound(new
                        {
                            mensaje = ex.Message
                        });
                    }
                })
                .RequireAuthorization(policy =>
                    policy.RequireRole("ADMIN"))
                .WithName("EliminarDetalleAtencion")
                .WithOpenApi();
        }
    }
}