using Data;
using DTOs;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace WebAPI
{
    public static class ReporteEndpoints
    {
        public static void MapReporteEndpoints(this WebApplication app)
        {
            app.MapGet("/reportes/estadisticas-turnos", async (
                DateTime? desde,
                DateTime? hasta,
                TurnosMedicosContext context) =>
            {
                var query = context.Atenciones
                    .Include(a => a.Medico)
                    .ThenInclude(m => m.Especialidad)
                    .AsQueryable();

                if (desde.HasValue)
                {
                    var fDesde = desde.Value.Date;
                    query = query.Where(a => a.FechaAtencion >= fDesde);
                }

                if (hasta.HasValue)
                {
                    var fHasta = hasta.Value.Date.AddDays(1).AddTicks(-1);
                    query = query.Where(a => a.FechaAtencion <= fHasta);
                }

                var atenciones = await query.ToListAsync();
                int total = atenciones.Count;

                var dto = new ReporteEstadisticasDTO
                {
                    FechaDesde = desde,
                    FechaHasta = hasta,
                    TotalTurnos = total,
                    Confirmados = atenciones.Count(a => a.Estado == EstadoAtencion.CONFIRMADA),
                    Pendientes = atenciones.Count(a => a.Estado == EstadoAtencion.PENDIENTE),
                    Cancelados = atenciones.Count(a => a.Estado == EstadoAtencion.CANCELADA),
                    PorEspecialidad = atenciones
                        .GroupBy(a => a.Medico?.Especialidad?.NombreEspecialidad ?? "Sin especialidad")
                        .Select(g => new ConteoItemDTO
                        {
                            Etiqueta = g.Key,
                            Cantidad = g.Count(),
                            Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList(),
                    PorEstado = atenciones
                        .GroupBy(a => a.Estado.ToString())
                        .Select(g => new ConteoItemDTO
                        {
                            Etiqueta = g.Key,
                            Cantidad = g.Count(),
                            Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList(),
                    PorMedico = atenciones
                        .GroupBy(a => $"{a.Medico?.Nombre} {a.Medico?.Apellido}".Trim())
                        .Select(g => new ConteoItemDTO
                        {
                            Etiqueta = string.IsNullOrWhiteSpace(g.Key) ? "Sin médico" : g.Key,
                            Cantidad = g.Count(),
                            Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ToList()
                };

                return Results.Ok(dto);
            })
            .WithName("GetReporteEstadisticasTurnos")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN"))
            .WithOpenApi();

            app.MapGet("/reportes/liquidacion-atenciones", async (
                string? nroMatricula,
                DateTime? desde,
                DateTime? hasta,
                TurnosMedicosContext context) =>
            {
                var query = context.Atenciones
                    .Include(a => a.Paciente)
                    .Include(a => a.Medico)
                    .ThenInclude(m => m.Especialidad)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(nroMatricula) && nroMatricula != "TODOS")
                {
                    query = query.Where(a => a.Medico.NroMatricula == nroMatricula);
                }

                if (desde.HasValue)
                {
                    var fDesde = desde.Value.Date;
                    query = query.Where(a => a.FechaAtencion >= fDesde);
                }

                if (hasta.HasValue)
                {
                    var fHasta = hasta.Value.Date.AddDays(1).AddTicks(-1);
                    query = query.Where(a => a.FechaAtencion <= fHasta);
                }

                var atenciones = await query.OrderByDescending(a => a.FechaAtencion).ToListAsync();
                var atencionIds = atenciones.Select(a => a.IdAtencion).ToList();

                var detalles = await context.Set<DetalleAtencion>()
                    .Where(d => atencionIds.Contains(d.IdAtencion))
                    .ToListAsync();

                var detallesPorAtencion = detalles
                    .GroupBy(d => d.IdAtencion)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var listaAtencionesLiquidacion = new List<AtencionLiquidacionDTO>();
                decimal montoTotalFacturado = 0m;
                int totalPrestaciones = 0;

                foreach (var a in atenciones)
                {
                    var items = detallesPorAtencion.TryGetValue(a.IdAtencion, out var dList)
                        ? dList.Select(d => new DetalleAtencionDTO
                        {
                            IdDetalleAtencion = d.IdDetalleAtencion,
                            Descripcion = d.Descripcion,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario
                        }).ToList()
                        : new List<DetalleAtencionDTO>();

                    decimal totalAtencion = items.Sum(i => i.Subtotal);

                    // Solo incluir en la liquidación atenciones que tengan prestaciones facturadas
                    if (items.Count == 0)
                    {
                        continue;
                    }

                    montoTotalFacturado += totalAtencion;
                    totalPrestaciones += items.Sum(i => i.Cantidad);

                    listaAtencionesLiquidacion.Add(new AtencionLiquidacionDTO
                    {
                        IdAtencion = a.IdAtencion,
                        FechaAtencion = a.FechaAtencion,
                        HoraAtencion = a.HoraAtencion,
                        PacienteNombre = $"{a.Paciente?.Nombre} {a.Paciente?.Apellido}".Trim(),
                        PacienteDni = a.Paciente?.DniPaciente ?? string.Empty,
                        MedicoNombre = $"{a.Medico?.Nombre} {a.Medico?.Apellido}".Trim(),
                        NroMatricula = a.Medico?.NroMatricula ?? string.Empty,
                        Especialidad = a.Medico?.Especialidad?.NombreEspecialidad ?? string.Empty,
                        Estado = a.Estado.ToString(),
                        TotalAtencion = totalAtencion,
                        Detalles = items
                    });
                }

                var medicoSeleccionado = !string.IsNullOrWhiteSpace(nroMatricula) && nroMatricula != "TODOS"
                    ? await context.Medicos.FirstOrDefaultAsync(m => m.NroMatricula == nroMatricula)
                    : null;

                var reporte = new ReporteLiquidacionDTO
                {
                    FechaDesde = desde,
                    FechaHasta = hasta,
                    NroMatricula = nroMatricula,
                    MedicoNombre = medicoSeleccionado != null ? $"{medicoSeleccionado.Nombre} {medicoSeleccionado.Apellido}".Trim() : "Todos los profesionales",
                    TotalAtenciones = listaAtencionesLiquidacion.Count,
                    TotalPrestaciones = totalPrestaciones,
                    MontoTotalFacturado = montoTotalFacturado,
                    Atenciones = listaAtencionesLiquidacion
                };

                return Results.Ok(reporte);
            })
            .WithName("GetReporteLiquidacionAtenciones")
            .RequireAuthorization(policy => policy.RequireRole("ADMIN", "MEDICO"))
            .WithOpenApi();
        }
    }
}
