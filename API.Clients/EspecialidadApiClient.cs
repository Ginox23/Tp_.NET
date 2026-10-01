using DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Clients
{
    public class EspecialidadApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<EspecialidadDTO>> GetAllAsync(string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync("especialidades");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener especialidades. Status: {response.StatusCode}. Detalle: {error}");
            }

            var dtos = await response.Content.ReadFromJsonAsync<IEnumerable<EspecialidadDTO>>();
            return dtos ?? new List<EspecialidadDTO>();
        }

        public static async Task<EspecialidadDTO> AddAsync(CreateEspecialidadDTO dto, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PostAsJsonAsync("especialidades", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        throw new Exception(errorProp.GetString() ?? "Error al crear la especialidad.");
                    }
                }
                catch (JsonException) { }

                throw new Exception($"Error al crear la especialidad: {error}");
            }

            return await response.Content.ReadFromJsonAsync<EspecialidadDTO>()
                ?? throw new Exception("La API no devolvió la especialidad creada.");
        }
    }
}
