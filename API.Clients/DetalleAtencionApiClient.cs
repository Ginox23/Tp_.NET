using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTOs;
using System.Net.Http.Json;

namespace API.Clients
{
    public class DetalleAtencionApiClient : BaseApiClient
    {
        public static async Task<DetalleAtencionDTO> AddAsync(
            int idAtencion,
            DetalleAtencionDTO dto,
            string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PostAsJsonAsync(
                $"atenciones/{idAtencion}/detalles",
                dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al agregar el detalle. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            return await response.Content
                .ReadFromJsonAsync<DetalleAtencionDTO>()
                ?? throw new Exception(
                    "La API no devolvió el detalle creado.");
        }


        public static async Task<IEnumerable<DetalleAtencionDTO>>
            GetByAtencionAsync(
                int idAtencion,
                string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.GetAsync(
                $"atenciones/{idAtencion}/detalles");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al obtener los detalles. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            return await response.Content
                .ReadFromJsonAsync<IEnumerable<DetalleAtencionDTO>>()
                ?? new List<DetalleAtencionDTO>();
        }


        public static async Task UpdateAsync(
            int idDetalleAtencion,
            DetalleAtencionDTO dto,
            string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PutAsJsonAsync(
                $"detalles/{idDetalleAtencion}",
                dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al actualizar el detalle. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }
        }


        public static async Task DeleteAsync(
            int idDetalleAtencion,
            string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.DeleteAsync(
                $"detalles/{idDetalleAtencion}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al eliminar el detalle. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }
        }
    }
}