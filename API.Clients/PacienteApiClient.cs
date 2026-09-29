using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace API.Clients
{
    public class PacienteApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<PacienteDTO>> GetAllAsync()
        {
            using var client = CreateHttpClient();

            var response = await client.GetAsync("/pacientes");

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
    }
}
