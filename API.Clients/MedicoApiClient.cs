using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace API.Clients
{
    public class MedicoApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<MedicoDTO>> GetAllAsync()
        {
            using var client = CreateHttpClient();

            var response = await client.GetAsync("medicos");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al obtener los médicos. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            var medicos = await response.Content
                .ReadFromJsonAsync<IEnumerable<MedicoDTO>>();

            return medicos ?? new List<MedicoDTO>();
        }
    }
}
