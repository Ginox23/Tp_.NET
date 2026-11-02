using DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Clients
{
    public class PacienteApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<PacienteDTO>> GetAllAsync(string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync("pacientes");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener los pacientes: {error}");
            }

            var pacientes = await response.Content.ReadFromJsonAsync<IEnumerable<PacienteDTO>>();
            return pacientes ?? new List<PacienteDTO>();
        }

        public static async Task<PacienteDTO?> GetByIdAsync(int id, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync($"pacientes/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener el paciente {id}: {error}");
            }

            return await response.Content.ReadFromJsonAsync<PacienteDTO>();
        }

        public static async Task<PacienteDTO> CrearAsync(PacienteCreacionDTO dto, string? token = null)
        {
            using var client = CreateHttpClient(token);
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
                    if (doc.RootElement.TryGetProperty("mensaje", out var mensajeProp))
                    {
                        throw new Exception(mensajeProp.GetString() ?? "Error al registrar el paciente.");
                    }
                }
                catch (JsonException) { }

                var detalle = string.IsNullOrWhiteSpace(error) ? response.StatusCode.ToString() : error;
                throw new Exception($"Error al crear el paciente: {detalle}");
            }

            return await response.Content.ReadFromJsonAsync<PacienteDTO>()
                ?? throw new Exception("La API no devolvió el paciente creado.");
        }

        public static async Task<bool> UpdateAsync(PacienteDTO dto, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PutAsJsonAsync("pacientes", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al actualizar el paciente: {error}");
            }

            return true;
        }

        public static async Task<bool> DeleteAsync(int id, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.DeleteAsync($"pacientes/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al eliminar el paciente: {error}");
            }

            return true;
        }

        public static async Task<IEnumerable<PacienteDTO>> GetByCriteriaAsync(string texto, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync($"pacientes/criteria?texto={Uri.EscapeDataString(texto)}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al buscar pacientes: {error}");
            }

            var pacientes = await response.Content.ReadFromJsonAsync<IEnumerable<PacienteDTO>>();
            return pacientes ?? new List<PacienteDTO>();
        }
    }
}
