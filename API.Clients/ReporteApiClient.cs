using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DTOs;

namespace API.Clients
{
    public class ReporteApiClient : BaseApiClient
    {
        public static async Task<ReporteEstadisticasDTO> GetEstadisticasTurnosAsync(
            DateTime? desde = null,
            DateTime? hasta = null,
            string? token = null)
        {
            using var client = CreateHttpClient(token);

            var queryParams = new List<string>();
            if (desde.HasValue)
                queryParams.Add($"desde={desde.Value:yyyy-MM-dd}");
            if (hasta.HasValue)
                queryParams.Add($"hasta={hasta.Value:yyyy-MM-dd}");

            string url = "reportes/estadisticas-turnos";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener el reporte de estadísticas: {error}");
            }

            return await response.Content.ReadFromJsonAsync<ReporteEstadisticasDTO>()
                ?? new ReporteEstadisticasDTO();
        }

        public static async Task<ReporteLiquidacionDTO> GetLiquidacionAtencionesAsync(
            string? nroMatricula = null,
            DateTime? desde = null,
            DateTime? hasta = null,
            string? token = null)
        {
            using var client = CreateHttpClient(token);

            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(nroMatricula))
                queryParams.Add($"nroMatricula={Uri.EscapeDataString(nroMatricula)}");
            if (desde.HasValue)
                queryParams.Add($"desde={desde.Value:yyyy-MM-dd}");
            if (hasta.HasValue)
                queryParams.Add($"hasta={hasta.Value:yyyy-MM-dd}");

            string url = "reportes/liquidacion-atenciones";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener el reporte de liquidación: {error}");
            }

            return await response.Content.ReadFromJsonAsync<ReporteLiquidacionDTO>()
                ?? new ReporteLiquidacionDTO();
        }
    }
}
