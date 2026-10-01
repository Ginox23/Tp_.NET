using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Clients
{
    public class PacienteApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<PacienteDTO>> GetAllAsync()
        {
            using var client = CreateHttpClient();

            var response = await client.GetAsync("pacientes");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al obtener los pacientes. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            var pacientes = await response.Content
                .ReadFromJsonAsync<IEnumerable<PacienteDTO>>();

            return pacientes ?? new List<PacienteDTO>();
        }

        public static async Task<bool> CrearAsync(PacienteCreacionDTO dto)
        {
            using var client = CreateHttpClient();

            var response = await client.PostAsJsonAsync("pacientes", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        throw new Exception(errorProp.GetString() ?? "Error al registrar el paciente.");
                    }
                }
                catch (JsonException) { }

                throw new Exception($"Error al registrar el paciente: {error}");
            }

            return true;
        }
    }
}
