using DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Clients
{
    public class UsuarioApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<UsuarioDTO>> GetAllAsync(string? rol = null, string? token = null)
        {
            using var client = CreateHttpClient(token);
            string url = string.IsNullOrWhiteSpace(rol)
                ? "usuarios"
                : $"usuarios?rol={Uri.EscapeDataString(rol)}";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener los usuarios. Status: {response.StatusCode}. Detalle: {error}");
            }

            var usuarios = await response.Content.ReadFromJsonAsync<IEnumerable<UsuarioDTO>>();
            return usuarios ?? new List<UsuarioDTO>();
        }

        public static async Task<UsuarioDTO?> GetByNombreAsync(string nombreUsuario, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync($"usuarios/{Uri.EscapeDataString(nombreUsuario)}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al buscar el usuario. Status: {response.StatusCode}. Detalle: {error}");
            }

            return await response.Content.ReadFromJsonAsync<UsuarioDTO>();
        }

        public static async Task BajaLogicaAsync(string nombreUsuario, string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PutAsync(
                $"usuarios/{Uri.EscapeDataString(nombreUsuario)}/baja-logica",
                null);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        throw new Exception(errorProp.GetString() ?? "No se pudo dar de baja al usuario.");
                    }
                }
                catch (JsonException) { }

                throw new Exception($"Error al dar de baja: {error}");
            }
        }

        public static async Task<IEnumerable<UsuarioPendienteDTO>> GetPendientesAsync(string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.GetAsync("usuarios/pendientes");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al obtener los usuarios pendientes. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            var usuarios = await response.Content
                .ReadFromJsonAsync<IEnumerable<UsuarioPendienteDTO>>();

            return usuarios ?? new List<UsuarioPendienteDTO>();
        }

        public static async Task ActivarAsync(string nombreUsuario, string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PutAsync(
                $"usuarios/{Uri.EscapeDataString(nombreUsuario)}/activar",
                null);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        throw new Exception(errorProp.GetString() ?? "Error al activar el usuario.");
                    }
                }
                catch (JsonException) { }

                throw new Exception(
                    $"Error al activar el usuario. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }
        }

        public static async Task RechazarAsync(int idUsuario, string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.DeleteAsync(
                $"usuarios/{idUsuario}/rechazar");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al rechazar el usuario. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }
        }
    }
}