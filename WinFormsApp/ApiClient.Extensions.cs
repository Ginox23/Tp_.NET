using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DTOs;

namespace WinFormsApp
{
    public static partial class ApiClient
    {
        // --- ESPECIALIDADES CRUD ---

        public static async Task<(bool Exito, string Mensaje)> ModificarEspecialidadAsync(int id, EspecialidadDTO dto)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.EspecialidadApiClient.UpdateAsync(id, dto, SesionActual?.Token);
                return (true, "Especialidad modificada con éxito.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public static async Task<(bool Exito, string Mensaje)> EliminarEspecialidadAsync(int id)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.EspecialidadApiClient.DeleteAsync(id, SesionActual?.Token);
                return (true, "Especialidad eliminada correctamente.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // --- MÉDICOS CRUD ---

        public static async Task<(bool Exito, string Mensaje)> ModificarMedicoAsync(string nroMatricula, MedicoDTO dto)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.MedicoApiClient.UpdateAsync(nroMatricula, dto, SesionActual?.Token);
                return (true, "Médico modificado con éxito.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public static async Task<(bool Exito, string Mensaje)> EliminarMedicoAsync(string nroMatricula)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.MedicoApiClient.DeleteAsync(nroMatricula, SesionActual?.Token);
                return (true, "Médico eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // --- PACIENTES CRUD ---

        public static async Task<List<PacienteDTO>> ObtenerTodosLosPacientesAsync()
        {
            try
            {
                ConfigurarToken();
                var res = await API.Clients.PacienteApiClient.GetAllAsync(SesionActual?.Token);
                return res.ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener pacientes: {ex.Message}");
                return new List<PacienteDTO>();
            }
        }

        public static async Task<(bool Exito, string Mensaje)> ModificarPacienteAsync(PacienteDTO dto)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.PacienteApiClient.UpdateAsync(dto, SesionActual?.Token);
                return (true, "Paciente modificado con éxito.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public static async Task<(bool Exito, string Mensaje)> EliminarPacienteAsync(int id)
        {
            try
            {
                ConfigurarToken();
                await API.Clients.PacienteApiClient.DeleteAsync(id, SesionActual?.Token);
                return (true, "Paciente eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        // --- ATENCIONES ---

        public static async Task<List<TurnoDTO>> ObtenerTodasLasAtencionesAsync()
        {
            try
            {
                ConfigurarToken();
                var res = await API.Clients.AtencionApiClient.GetAllAsync(SesionActual?.Token);
                return res.ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener turnos: {ex.Message}");
                return new List<TurnoDTO>();
            }
        }

        public static async Task<List<TurnoDTO>> ObtenerTurnosPacienteAsync(int idPaciente)
        {
            try
            {
                ConfigurarToken();
                var res = await API.Clients.AtencionApiClient.GetByPacienteAsync(idPaciente, SesionActual?.Token);
                return res.ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener turnos del paciente: {ex.Message}");
                return new List<TurnoDTO>();
            }
        }

        // --- REPORTES ---

        public static async Task<ReporteEstadisticasDTO?> ObtenerReporteEstadisticasAsync(DateTime? desde = null, DateTime? hasta = null)
        {
            try
            {
                ConfigurarToken();
                return await API.Clients.ReporteApiClient.GetEstadisticasTurnosAsync(desde, hasta, SesionActual?.Token);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en reporte estadísticas: {ex.Message}");
                return null;
            }
        }

        public static async Task<ReporteLiquidacionDTO?> ObtenerReporteLiquidacionAsync(string? nroMatricula = null, DateTime? desde = null, DateTime? hasta = null)
        {
            try
            {
                ConfigurarToken();
                return await API.Clients.ReporteApiClient.GetLiquidacionAtencionesAsync(nroMatricula, desde, hasta, SesionActual?.Token);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en reporte liquidación: {ex.Message}");
                return null;
            }
        }
    }
}
