using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class LoginEndpoints
    {
        public static void MapLoginEndpoints(this IEndpointRouteBuilder app)
        {
            var handler = async (LoginDto dto, ILoginService loginService) =>
            {
                var result = await loginService.LoginAsync(dto);
                if (result == null)
                {
                    return Results.Unauthorized();
                }

                return Results.Ok(result);
            };

            app.MapPost("/auth/login", handler)
            .WithName("Login")
            .WithOpenApi();

            app.MapPost("/api/auth/login", handler)
            .WithName("ApiLogin")
            .WithOpenApi();
        }
    }
}