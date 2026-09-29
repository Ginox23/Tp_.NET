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
            BaseAddress = new Uri("http://localhost:5000/"), // Ajustado al puerto de tu WebAPI
            Timeout = TimeSpan.FromSeconds(7)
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

                var response = await _httpClient.PostAsync("auth/login", jsonContent);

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
            catch (OperationCanceledException)
            {
                return (false, $"Tiempo de espera agotado. La WebAPI no responde.\nVerifica que la WebAPI esté ejecutándose.");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI en {_httpClient.BaseAddress}.\nVerifica que la WebAPI esté iniciada.\n(Detalle: {ex.Message})");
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
            catch (OperationCanceledException)
            {
                return (false, "Tiempo de espera agotado. La WebAPI no responde.\nVerifica que la WebAPI esté ejecutándose.");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI en {_httpClient.BaseAddress}.\nVerifica que la WebAPI esté iniciada.\n(Detalle: {ex.Message})");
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

        // Método para crear una nueva especialidad
        public static async Task<(bool Exito, string Mensaje)> CrearEspecialidadAsync(CreateEspecialidadDTO dto)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("especialidades", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Especialidad creada con éxito.");
                }

                var errorBody = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(errorBody);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, errorProp.GetString() ?? "Error al crear la especialidad.");
                    }
                }
                catch { }

                return (false, string.IsNullOrWhiteSpace(errorBody) ? $"Error en el servidor: {response.StatusCode}" : errorBody);
            }
            catch (OperationCanceledException)
            {
                return (false, "Tiempo de espera agotado. La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // Método para crear un nuevo médico
        public static async Task<(bool Exito, string Mensaje)> CrearMedicoAsync(CreateMedicoDTO dto)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(dto);
                var jsonContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("medicos", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Médico creado con éxito.");
                }

                var errorBody = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(errorBody);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, errorProp.GetString() ?? "Error al crear el médico.");
                    }
                }
                catch { }

                return (false, string.IsNullOrWhiteSpace(errorBody) ? $"Error en el servidor: {response.StatusCode}" : errorBody);
            }
            catch (OperationCanceledException)
            {
                return (false, "Tiempo de espera agotado. La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (false, $"No se pudo conectar con la WebAPI: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // Método para buscar un usuario por su nombre de usuario
        public static async Task<(bool Exito, UsuarioDTO? Usuario, string Mensaje)> BuscarUsuarioPorNombreAsync(string nombreUsuario)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/usuarios/{nombreUsuario}");
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var usuario = JsonSerializer.Deserialize<UsuarioDTO>(content, _jsonOptions);
                    return (true, usuario, "Usuario encontrado.");
                }

                try
                {
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, null, errorProp.GetString() ?? "Usuario no encontrado.");
                    }
                }
                catch { }

                return (false, null, "Usuario no encontrado.");
            }
            catch (Exception ex)
            {
                return (false, null, $"Error de conexión: {ex.Message}");
            }
        }

        // Método para obtener todos los usuarios
        public static async Task<List<UsuarioDTO>> ObtenerTodosLosUsuariosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/usuarios");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<UsuarioDTO>>(content, _jsonOptions) ?? new List<UsuarioDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener usuarios: {ex.Message}");
            }
            return new List<UsuarioDTO>();
        }

        // Método para obtener usuarios filtrados por rol (PACIENTE o MEDICO)
        public static async Task<List<UsuarioDTO>> ObtenerUsuariosPorRolAsync(string rol)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/usuarios?rol={Uri.EscapeDataString(rol)}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<UsuarioDTO>>(content, _jsonOptions) ?? new List<UsuarioDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener usuarios por rol: {ex.Message}");
            }
            return new List<UsuarioDTO>();
        }

        // Método para realizar la baja lógica de un usuario
        public static async Task<(bool Exito, string Mensaje)> BajaLogicaUsuarioAsync(string nombreUsuario)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/usuarios/{nombreUsuario}/baja-logica", null);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(content);
                        if (doc.RootElement.TryGetProperty("mensaje", out var msgProp))
                        {
                            return (true, msgProp.GetString() ?? "Usuario dado de baja lógica.");
                        }
                    }
                    catch { }
                    return (true, "Usuario dado de baja lógica con éxito.");
                }

                try
                {
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, errorProp.GetString() ?? "No se pudo dar de baja al usuario.");
                    }
                }
                catch { }

                return (false, $"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return (false, $"Error al conectar con el servidor: {ex.Message}");
            }
        }

        // Método para reactivar un usuario
        public static async Task<(bool Exito, string Mensaje)> ActivarUsuarioAsync(string nombreUsuario)
        {
            try
            {
                var response = await _httpClient.PutAsync($"api/usuarios/{nombreUsuario}/activar", null);
                var content = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(content);
                        if (doc.RootElement.TryGetProperty("mensaje", out var msgProp))
                        {
                            return (true, msgProp.GetString() ?? "Usuario reactivado con éxito.");
                        }
                    }
                    catch { }
                    return (true, "Usuario reactivado con éxito.");
                }

                try
                {
                    using var doc = JsonDocument.Parse(content);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        return (false, errorProp.GetString() ?? "No se pudo reactivar al usuario.");
                    }
                }
                catch { }

                return (false, $"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return (false, $"Error al conectar con el servidor: {ex.Message}");
            }
        }

        // Método para obtener todos los médicos
        public static async Task<List<MedicoDTO>> ObtenerTodosLosMedicosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("medicos");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<MedicoDTO>>(content, _jsonOptions) ?? new List<MedicoDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener médicos: {ex.Message}");
            }
            return new List<MedicoDTO>();
        }
        public static async Task<List<TurnoDTO>> ObtenerTurnosMedicoAsync(string nroMatricula)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/atenciones/medico/{nroMatricula}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<TurnoDTO>>(json, _jsonOptions) ?? new List<TurnoDTO>();
                }
            }
            catch { }
            return new List<TurnoDTO>();
        }
    }
}
