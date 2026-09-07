using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DTOs;

namespace WinFormsApp
{
    public static class ApiClient
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/") // Ajustado al puerto de tu WebAPI
        };

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Propiedad global para almacenar los datos del usuario logueado en memoria
        public static UserSessionDto? SesionActual { get; private set; }

        public static async Task<(bool Exito, string Mensaje)> LoginAsync(string nombreUsuario, string contrasena)
        {
            try
            {
                var loginDto = new LoginDto
                {
                    NombreUsuario = nombreUsuario,
                    Contrasena = contrasena
                };

                string jsonString = JsonSerializer.Serialize(loginDto);
                var jsonContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/auth/login", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    SesionActual = JsonSerializer.Deserialize<UserSessionDto>(responseBody, _jsonOptions);
                    return (true, "Inicio de sesión exitoso.");
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                         response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    return (false, "Usuario o contraseña incorrectos.");
                }

                return (false, $"Error en el servidor: {response.StatusCode}");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI en {_httpClient.BaseAddress}.\nDetalle: {ex.Message}\n\nVerifica qué puerto abrió la WebAPI en Swagger/consola.");
            }
            catch (Exception ex)
            {
                return (false, $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        public static void CerrarSesion()
        {
            SesionActual = null;
        }

        public static async Task<(bool Exito, string Mensaje)> RegistrarPacienteAsync(PacienteCreacionDTO dto)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("pacientes", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Paciente registrado con éxito.");
                }

                var errorBody = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(errorBody);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, errorProp.GetString() ?? "Error al registrar paciente.");
                    }
                }
                catch
                {
                    // Si no es JSON con propiedad error, se usa el mensaje directo
                }

                return (false, string.IsNullOrWhiteSpace(errorBody) ? $"Error en el servidor: {response.StatusCode}" : errorBody);
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI en {_httpClient.BaseAddress}.\nDetalle: {ex.Message}\n\nVerifica qué puerto abrió la WebAPI en Swagger/consola.");
            }
            catch (Exception ex)
            {
                return (false, $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // Método para obtener las especialidades
        public static async Task<List<EspecialidadDTO>> ObtenerEspecialidadesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("especialidades");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<EspecialidadDTO>>(content, _jsonOptions)
                           ?? new List<EspecialidadDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener especialidades: {ex.Message}");
            }

            return new List<EspecialidadDTO>();
        }

        // Método para obtener los médicos según la especialidad seleccionada
        public static async Task<List<MedicoDTO>> ObtenerMedicosPorEspecialidadAsync(int especialidadId)
        {
            try
            {
                var response = await _httpClient.GetAsync("medicos");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var todosLosMedicos = JsonSerializer.Deserialize<List<MedicoDTO>>(content, _jsonOptions)
                                         ?? new List<MedicoDTO>();

                    // Filtrado local
                    return todosLosMedicos.Where(m => m.IdEspecialidad == especialidadId).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener médicos: {ex.Message}");
            }

            return new List<MedicoDTO>();
        }

        // Método para agendar el turno
        public static async Task<(bool Exito, string Mensaje)> AgendarTurnoAsync(CrearTurnoDTO dto)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/turnos/agendar", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "¡Turno agendado con éxito!");
                }

                var errorMsg = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(errorMsg) ? "No se pudo agendar el turno." : errorMsg);
            }
            catch (Exception ex)
            {
                return (false, $"Error al conectar con el servidor: {ex.Message}");
            }
        }
    }
}
