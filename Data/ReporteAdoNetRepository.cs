using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Data
{
    /// <summary>
    /// Repositorio de acceso a datos utilizando ADO.NET puro (SqlConnection, SqlCommand, SqlDataReader)
    /// para cumplir con el requerimiento de la cátedra de acceso a datos mediante ADO.NET.
    /// </summary>
    public class ReporteAdoNetRepository
    {
        private readonly string _connectionString;

        public ReporteAdoNetRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=localhost\\SQLEXPRESS;Database=TurnosMedicos;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public async Task<ReporteEstadisticasDTO> ObtenerEstadisticasTurnosAsync(DateTime? desde, DateTime? hasta)
        {
            var registros = new List<(int IdAtencion, DateTime Fecha, string Estado, string Especialidad, string Medico)>();

            const string query = @"
                SELECT 
                    a.IdAtencion,
                    a.FechaAtencion,
                    a.Estado,
                    COALESCE(e.NombreEspecialidad, 'Sin especialidad') AS NombreEspecialidad,
                    LTRIM(RTRIM(CONCAT(u.Nombre, ' ', u.Apellido))) AS NombreMedico
                FROM Atenciones a
                LEFT JOIN Usuarios u ON a.IdMedico = u.IdUsuario
                LEFT JOIN Especialidades e ON u.IdEspecialidad = e.IdEspecialidad
                WHERE (@fDesde IS NULL OR a.FechaAtencion >= @fDesde)
                  AND (@fHasta IS NULL OR a.FechaAtencion <= @fHasta);";

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    command.CommandType = CommandType.Text;

                    if (desde.HasValue)
                        command.Parameters.AddWithValue("@fDesde", desde.Value.Date);
                    else
                        command.Parameters.AddWithValue("@fDesde", DBNull.Value);

                    if (hasta.HasValue)
                        command.Parameters.AddWithValue("@fHasta", hasta.Value.Date.AddDays(1).AddTicks(-1));
                    else
                        command.Parameters.AddWithValue("@fHasta", DBNull.Value);

                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int idAtencion = reader.GetInt32(0);
                            DateTime fecha = reader.GetDateTime(1);
                            string estado = reader.IsDBNull(2) ? "PENDIENTE" : reader.GetString(2).Trim().ToUpperInvariant();
                            string especialidad = reader.IsDBNull(3) ? "Sin especialidad" : reader.GetString(3);
                            string medico = reader.IsDBNull(4) ? "Sin médico" : reader.GetString(4);

                            if (string.IsNullOrWhiteSpace(medico))
                                medico = "Sin médico";

                            registros.Add((idAtencion, fecha, estado, especialidad, medico));
                        }
                    }
                }
            }

            int total = registros.Count;

            // Conteo por estado de atención
            int confirmados = registros.Count(r => r.Estado.Equals("CONFIRMADA", StringComparison.OrdinalIgnoreCase));
            int pendientes = registros.Count(r => r.Estado.Equals("PENDIENTE", StringComparison.OrdinalIgnoreCase));
            int cancelados = registros.Count(r => r.Estado.Equals("CANCELADA", StringComparison.OrdinalIgnoreCase));

            var porEspecialidad = registros
                .GroupBy(r => r.Especialidad)
                .Select(g => new ConteoItemDTO
                {
                    Etiqueta = g.Key,
                    Cantidad = g.Count(),
                    Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            var porEstado = registros
                .GroupBy(r => r.Estado)
                .Select(g => new ConteoItemDTO
                {
                    Etiqueta = g.Key,
                    Cantidad = g.Count(),
                    Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            var porMedico = registros
                .GroupBy(r => r.Medico)
                .Select(g => new ConteoItemDTO
                {
                    Etiqueta = g.Key,
                    Cantidad = g.Count(),
                    Porcentaje = total > 0 ? Math.Round((double)g.Count() * 100 / total, 1) : 0
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            return new ReporteEstadisticasDTO
            {
                FechaDesde = desde,
                FechaHasta = hasta,
                TotalTurnos = total,
                Confirmados = confirmados,
                Pendientes = pendientes,
                Cancelados = cancelados,
                PorEspecialidad = porEspecialidad,
                PorEstado = porEstado,
                PorMedico = porMedico
            };
        }
    }
}
