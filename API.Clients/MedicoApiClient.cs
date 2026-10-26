using DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Clients
{
    public class MedicoApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<MedicoDTO>> GetAllAsync(string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync("medicos");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener los médicos. Status: {response.StatusCode}. Detalle: {error}");
            }

            var medicos = await response.Content.ReadFromJsonAsync<IEnumerable<MedicoDTO>>();
            return medicos ?? new List<MedicoDTO>();
        }

        public static async Task<MedicoDTO?> GetByMatriculaAsync(string nroMatricula, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync($"medicos/{nroMatricula}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener el médico {nroMatricula}: {error}");
            }

            return await response.Content.ReadFromJsonAsync<MedicoDTO>();
        }

        public static async Task<MedicoDTO> AddAsync(CreateMedicoDTO dto, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PostAsJsonAsync("medicos", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(error);
                    if (doc.RootElement.TryGetProperty("error", out var errorProp))
                    {
                        throw new Exception(errorProp.GetString() ?? "Error al crear el médico.");
                    }
                }
                catch (JsonException) { }

                throw new Exception($"Error al crear el médico: {error}");
            }

            return await response.Content.ReadFromJsonAsync<MedicoDTO>()
                ?? throw new Exception("La API no devolvió el médico creado.");
        }

        public static async Task<bool> UpdateAsync(string nroMatricula, MedicoDTO dto, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PutAsJsonAsync($"medicos/{nroMatricula}", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al actualizar el médico: {error}");
            }

            return true;
        }

        public static async Task<bool> DeleteAsync(string nroMatricula, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.DeleteAsync($"medicos/{nroMatricula}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al eliminar el médico: {error}");
            }

            return true;
        }
    }
}
