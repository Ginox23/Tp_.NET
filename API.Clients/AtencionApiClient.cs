using DTOs;
using System.Net.Http.Json;

namespace API.Clients
{
    public class AtencionApiClient : BaseApiClient
    {
        public static async Task<IEnumerable<TurnoDTO>> GetAllAsync(string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync("atenciones");
            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener los turnos. Status: {response.StatusCode}. Detalle: {error}");
            }
            var turnos = await response.Content.ReadFromJsonAsync<IEnumerable<TurnoDTO>>();
            return turnos ?? new List<TurnoDTO>();
        }
        public static async Task<IEnumerable<TurnoDTO>> GetByPacienteAsync(int idPaciente, string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.GetAsync($"atenciones/paciente/{idPaciente}");
            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al obtener los turnos del paciente. Status: {response.StatusCode}. Detalle: {error}");
            }
            var turnos = await response.Content.ReadFromJsonAsync<IEnumerable<TurnoDTO>>();
            return turnos ?? new List<TurnoDTO>();
        }
        public static async Task<IEnumerable<TurnoDTO>> GetByMedicoAsync(string nroMatricula,string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.GetAsync(
                $"atenciones/medico/{nroMatricula}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al obtener los turnos del médico. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            var turnos = await response.Content
                .ReadFromJsonAsync<IEnumerable<TurnoDTO>>();

            return turnos ?? new List<TurnoDTO>();
        }
        public static async Task<TurnoDTO> AddAsync(CrearTurnoDTO dto,string? token = null)
        {
            using var client = CreateHttpClient(token);

            var response = await client.PostAsJsonAsync(
                "atenciones",
                dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al crear el turno. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            var turno = await response.Content
                .ReadFromJsonAsync<TurnoDTO>();

            return turno
                ?? throw new Exception("La API no devolvió el turno creado.");
        }
        public static async Task ConfirmarAsync(int idAtencion,string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PatchAsync($"/atenciones/{idAtencion}/confirmar", null);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al confirmar el turno. Status: {response.StatusCode}. Detalle: {error}");
            }
        }
        public static async Task CancelarAsync(int idAtencion,string? token = null)
        {
            using var client = CreateHttpClient(token);
            var response = await client.PatchAsync($"/atenciones/{idAtencion}/cancelar", null);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error al cancelar el turno. Status: {response.StatusCode}. Detalle: {error}");
            }
        }
    }
}