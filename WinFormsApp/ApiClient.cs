using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DTOs;

namespace WinFormsApp
{
    public static partial class ApiClient
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/"),
            Timeout = TimeSpan.FromSeconds(7)
        };

        private static readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        // Usuario actualmente logueado.
        public static UserSessionDto? SesionActual { get; private set; }

        // Configura el token JWT para las peticiones que requieren autenticación.
        private static void ConfigurarToken()
        {
            if (!string.IsNullOrWhiteSpace(SesionActual?.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        SesionActual.Token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        // LOGIN

        public static async Task<(bool Exito, string Mensaje)> LoginAsync(
            string nombreUsuario,
            string contrasena)
        {
            try
            {
                var loginDto = new LoginDto
                {
                    NombreUsuario = nombreUsuario,
                    Contrasena = contrasena
                };

                string jsonString = JsonSerializer.Serialize(loginDto);

                var jsonContent = new StringContent(
                    jsonString,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    "auth/login",
                    jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody =
                        await response.Content.ReadAsStringAsync();

                    SesionActual =
                        JsonSerializer.Deserialize<UserSessionDto>(
                            responseBody,
                            _jsonOptions);

                    ConfigurarToken();

                    return (
                        true,
                        "Inicio de sesión exitoso.");
                }

                if (response.StatusCode ==
                        System.Net.HttpStatusCode.Unauthorized ||
                    response.StatusCode ==
                        System.Net.HttpStatusCode.BadRequest)
                {
                    return (
                        false,
                        "Usuario o contraseña incorrectos.");
                }

                return (
                    false,
                    $"Error en el servidor: {response.StatusCode}");
            }
            catch (OperationCanceledException)
            {
                return (
                    false,
                    "Tiempo de espera agotado. " +
                    "La WebAPI no responde.\n" +
                    "Verifica que la WebAPI esté ejecutándose.");
            }
            catch (HttpRequestException ex)
            {
                return (
                    false,
                    $"No se pudo conectar con la WebAPI en " +
                    $"{_httpClient.BaseAddress}.\n" +
                    $"Verifica que la WebAPI esté iniciada.\n" +
                    $"(Detalle: {ex.Message})");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // CERRAR SESIÓN

        public static void CerrarSesion()
        {
            SesionActual = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        // PACIENTES

        public static async Task<(bool Exito, string Mensaje)>
            RegistrarPacienteAsync(PacienteCreacionDTO dto)
        {
            try
            {
                string jsonString =
                    JsonSerializer.Serialize(dto);

                var jsonContent = new StringContent(
                    jsonString,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    "pacientes",
                    jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (
                        true,
                        "Paciente registrado con éxito.");
                }

                var errorBody =
                    await response.Content.ReadAsStringAsync();

                try
                {
                    using var doc =
                        JsonDocument.Parse(errorBody);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            errorProp.GetString() ??
                            "Error al registrar paciente.");
                    }
                }
                catch
                {
                    
                }

                return (
                    false,
                    string.IsNullOrWhiteSpace(errorBody)
                        ? $"Error en el servidor: {response.StatusCode}"
                        : errorBody);
            }
            catch (OperationCanceledException)
            {
                return (
                    false,
                    "Tiempo de espera agotado. " +
                    "La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (
                    false,
                    $"No se pudo conectar con la WebAPI: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // ESPECIALIDADES

        public static async Task<List<EspecialidadDTO>>
            ObtenerEspecialidadesAsync()
        {
            try
            {
                var response =
                    await _httpClient.GetAsync("especialidades");

                if (response.IsSuccessStatusCode)
                {
                    var content =
                        await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<
                        List<EspecialidadDTO>>(
                            content,
                            _jsonOptions)
                        ?? new List<EspecialidadDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener especialidades: {ex.Message}");
            }

            return new List<EspecialidadDTO>();
        }

        // MÉDICOS POR ESPECIALIDAD

        public static async Task<List<MedicoDTO>>
            ObtenerMedicosPorEspecialidadAsync(int especialidadId)
        {
            try
            {
                var response =
                    await _httpClient.GetAsync("medicos");

                if (response.IsSuccessStatusCode)
                {
                    var content =
                        await response.Content.ReadAsStringAsync();

                    var todosLosMedicos =
                        JsonSerializer.Deserialize<
                            List<MedicoDTO>>(
                                content,
                                _jsonOptions)
                        ?? new List<MedicoDTO>();

                    return todosLosMedicos
                        .Where(m =>
                            m.IdEspecialidad == especialidadId)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener médicos: {ex.Message}");
            }

            return new List<MedicoDTO>();
        }

        // AGENDAR TURNO

        public static async Task<(bool Exito, string Mensaje)>
            AgendarTurnoAsync(CrearTurnoDTO dto)
        {
            try
            {
                ConfigurarToken();

                string jsonString =
                    JsonSerializer.Serialize(dto);

                var jsonContent = new StringContent(
                    jsonString,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    "atenciones",
                    jsonContent);

                var responseBody =
                    await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return (
                        true,
                        "¡Turno agendado con éxito!");
                }

                return (
                    false,
                    $"HTTP {(int)response.StatusCode} - " +
                    $"{response.StatusCode}\n\n" +
                    $"Respuesta de la API:\n{responseBody}");
            }
            catch (OperationCanceledException)
            {
                return (
                    false,
                    "Tiempo de espera agotado. " +
                    "La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (
                    false,
                    $"Error al conectar con el servidor: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // CREAR ESPECIALIDAD

        public static async Task<(bool Exito, string Mensaje)>
            CrearEspecialidadAsync(CreateEspecialidadDTO dto)
        {
            try
            {
                ConfigurarToken();

                string jsonString =
                    JsonSerializer.Serialize(dto);

                var jsonContent = new StringContent(
                    jsonString,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    "especialidades",
                    jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (
                        true,
                        "Especialidad creada con éxito.");
                }

                var errorBody =
                    await response.Content.ReadAsStringAsync();

                try
                {
                    using var doc =
                        JsonDocument.Parse(errorBody);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            errorProp.GetString() ??
                            "Error al crear la especialidad.");
                    }
                }
                catch
                {
                }

                return (
                    false,
                    string.IsNullOrWhiteSpace(errorBody)
                        ? $"Error en el servidor: {response.StatusCode}"
                        : errorBody);
            }
            catch (OperationCanceledException)
            {
                return (
                    false,
                    "Tiempo de espera agotado. " +
                    "La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (
                    false,
                    $"No se pudo conectar con la WebAPI: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // CREAR MÉDICO

        public static async Task<(bool Exito, string Mensaje)>
            CrearMedicoAsync(CreateMedicoDTO dto)
        {
            try
            {
                ConfigurarToken();

                string jsonString =
                    JsonSerializer.Serialize(dto);

                var jsonContent = new StringContent(
                    jsonString,
                    Encoding.UTF8,
                    "application/json");

                var response = await _httpClient.PostAsync(
                    "medicos",
                    jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    return (
                        true,
                        "Médico creado con éxito.");
                }

                var errorBody =
                    await response.Content.ReadAsStringAsync();

                try
                {
                    using var doc =
                        JsonDocument.Parse(errorBody);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            errorProp.GetString() ??
                            "Error al crear el médico.");
                    }
                }
                catch
                {
                }

                return (
                    false,
                    string.IsNullOrWhiteSpace(errorBody)
                        ? $"Error en el servidor: {response.StatusCode}"
                        : errorBody);
            }
            catch (OperationCanceledException)
            {
                return (
                    false,
                    "Tiempo de espera agotado. " +
                    "La WebAPI no responde.");
            }
            catch (HttpRequestException ex)
            {
                return (
                    false,
                    $"No se pudo conectar con la WebAPI: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        // USUARIOS
      
        public static async Task<(
            bool Exito,
            UsuarioDTO? Usuario,
            string Mensaje)>
            BuscarUsuarioPorNombreAsync(string nombreUsuario)
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.GetAsync(
                        $"usuarios/{nombreUsuario}");

                var content =
                    await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var usuario =
                        JsonSerializer.Deserialize<UsuarioDTO>(
                            content,
                            _jsonOptions);

                    return (
                        true,
                        usuario,
                        "Usuario encontrado.");
                }

                try
                {
                    using var doc =
                        JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            null,
                            errorProp.GetString() ??
                            "Usuario no encontrado.");
                    }
                }
                catch
                {
                }

                return (
                    false,
                    null,
                    "Usuario no encontrado.");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    null,
                    $"Error de conexión: {ex.Message}");
            }
        }

        public static async Task<List<UsuarioDTO>>
            ObtenerTodosLosUsuariosAsync()
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.GetAsync(
                        "usuarios");

                if (response.IsSuccessStatusCode)
                {
                    var content =
                        await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<
                        List<UsuarioDTO>>(
                            content,
                            _jsonOptions)
                        ?? new List<UsuarioDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener usuarios: {ex.Message}");
            }

            return new List<UsuarioDTO>();
        }

        public static async Task<List<UsuarioDTO>>
            ObtenerUsuariosPorRolAsync(string rol)
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.GetAsync(
                        $"usuarios?rol={Uri.EscapeDataString(rol)}");

                if (response.IsSuccessStatusCode)
                {
                    var content =
                        await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<
                        List<UsuarioDTO>>(
                            content,
                            _jsonOptions)
                        ?? new List<UsuarioDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener usuarios por rol: {ex.Message}");
            }

            return new List<UsuarioDTO>();
        }

        public static async Task<(bool Exito, string Mensaje)>
            BajaLogicaUsuarioAsync(string nombreUsuario)
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.PutAsync(
                        $"usuarios/{nombreUsuario}/baja-logica",
                        null);

                var content =
                    await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        using var doc =
                            JsonDocument.Parse(content);

                        if (doc.RootElement.TryGetProperty(
                            "mensaje",
                            out var msgProp))
                        {
                            return (
                                true,
                                msgProp.GetString() ??
                                "Usuario dado de baja lógica.");
                        }
                    }
                    catch
                    {
                    }

                    return (
                        true,
                        "Usuario dado de baja lógica con éxito.");
                }

                try
                {
                    using var doc =
                        JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            errorProp.GetString() ??
                            "No se pudo dar de baja al usuario.");
                    }
                }
                catch
                {
                }

                return (
                    false,
                    $"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Error al conectar con el servidor: {ex.Message}");
            }
        }

        public static async Task<(bool Exito, string Mensaje)>
            ActivarUsuarioAsync(string nombreUsuario)
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.PutAsync(
                        $"usuarios/{nombreUsuario}/activar",
                        null);

                var content =
                    await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        using var doc =
                            JsonDocument.Parse(content);

                        if (doc.RootElement.TryGetProperty(
                            "mensaje",
                            out var msgProp))
                        {
                            return (
                                true,
                                msgProp.GetString() ??
                                "Usuario reactivado con éxito.");
                        }
                    }
                    catch
                    {
                    }

                    return (
                        true,
                        "Usuario reactivado con éxito.");
                }

                try
                {
                    using var doc =
                        JsonDocument.Parse(content);

                    if (doc.RootElement.TryGetProperty(
                        "error",
                        out var errorProp))
                    {
                        return (
                            false,
                            errorProp.GetString() ??
                            "No se pudo reactivar al usuario.");
                    }
                }
                catch
                {
                }

                return (
                    false,
                    $"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return (
                    false,
                    $"Error al conectar con el servidor: {ex.Message}");
            }
        }

        // MÉDICOS

        public static async Task<List<MedicoDTO>>
            ObtenerTodosLosMedicosAsync()
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.GetAsync("medicos");

                if (response.IsSuccessStatusCode)
                {
                    var content =
                        await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<
                        List<MedicoDTO>>(
                            content,
                            _jsonOptions)
                        ?? new List<MedicoDTO>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener médicos: {ex.Message}");
            }

            return new List<MedicoDTO>();
        }

         // TURNOS DEL MÉDICO

        public static async Task<List<TurnoDTO>>
            ObtenerTurnosMedicoAsync(string nroMatricula)
        {
            try
            {
                ConfigurarToken();

                var response =
                    await _httpClient.GetAsync(
                        $"atenciones/medico/{nroMatricula}");

                if (response.IsSuccessStatusCode)
                {
                    var json =
                        await response.Content.ReadAsStringAsync();

                    return JsonSerializer.Deserialize<
                        List<TurnoDTO>>(
                            json,
                            _jsonOptions)
                        ?? new List<TurnoDTO>();
                }

                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener turnos del médico: " +
                    $"{response.StatusCode}");

                return new List<TurnoDTO>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Error al obtener turnos del médico: {ex.Message}");

                return new List<TurnoDTO>();
            }
        }
    }
}