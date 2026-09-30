using WebAPI;
using Application.Services;
using Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Dependency Injection (Pacientes)
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<IPacienteService, PacienteService>();

// Add Dependency Injection (M�dicos)
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();
builder.Services.AddScoped<IMedicoService, MedicoService>();

// Add Dependency Injection (Especialidades - si corresponde)
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();

// Add Dependency Injection (Atenciones)
builder.Services.AddScoped<IAtencionRepository, AtencionRepository>();
builder.Services.AddScoped<IAtencionService, AtencionService>();

builder.Services.AddScoped<IRegistroService, RegistroService>();
builder.Services.AddScoped<ILoginService, LoginService>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Registra TurnosMedicosContext en la aplicaci�n para que ASP.NET Core pueda crear y utilizar el contexto de Entity Framework Core.
builder.Services.AddDbContext<TurnosMedicosContext>();

var app = builder.Build();

// Ejecuci�n del Data Seeding al arrancar la WebAPI
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<TurnosMedicosContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurri� un error al poblar la base de datos.");
    }
}

app.UseSwagger();
app.UseSwaggerUI();

//if (!app.Environment.IsDevelopment())
//{
//    app.UseHttpsRedirection();
//}

// Map endpoints
app.MapPacienteEndpoints();
app.MapEspecialidadEndpoints();
app.MapMedicoEndpoints();
app.MapLoginEndpoints();
app.MapUsuarioEndpoints();
app.MapAtencionEndpoints();
app.MapRegistroEndpoints();

app.Run();