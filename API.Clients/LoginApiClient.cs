using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace API.Clients
{
    public class LoginApiClient : BaseApiClient
    {
        public static async Task<UserSessionDto?> LoginAsync(LoginDto dto)
        {
            using var client = CreateHttpClient();

            var response = await client.PostAsJsonAsync(
                "auth/login",
                dto);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Error al iniciar sesión. " +
                    $"Status: {response.StatusCode}. Detalle: {error}");
            }

            return await response.Content
                .ReadFromJsonAsync<UserSessionDto>();
        }
    }
}