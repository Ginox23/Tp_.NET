using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace API.Clients
{
    public class UsuarioApiClient : BaseApiClient
    {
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

        public static async Task ActivarAsync(string nombreUsuario,string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PutAsync(
                $"usuarios/{Uri.EscapeDataString(nombreUsuario)}/activar",
                null);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al activar el usuario. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }
        }

        public static async Task RechazarAsync(int idUsuario,string? token = null)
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