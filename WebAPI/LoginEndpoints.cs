using Application.Services;
using DTOs;

namespace WebAPI
{
    public static class LoginEndpoints
    {
        public static void MapLoginEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/api/auth/login", async (LoginDto dto, ILoginService loginService) =>
            {
                var result = await loginService.LoginAsync(dto);
                if (result == null)
                {
                    return Results.Unauthorized();
                }

                return Results.Ok(result);
            })
            .WithName("Login")
            .WithOpenApi();
        }
    }
}