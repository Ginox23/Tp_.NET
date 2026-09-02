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

// Add Dependency Injection (Médicos)
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();
builder.Services.AddScoped<IMedicoService, MedicoService>();

// Add Dependency Injection (Especialidades - si corresponde)
builder.Services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
builder.Services.AddScoped<IEspecialidadService, EspecialidadService>();

// Registra TurnosMedicosContext en la aplicación para que ASP.NET Core pueda crear y utilizar el contexto de Entity Framework Core.
builder.Services.AddDbContext<TurnosMedicosContext>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TurnosMedicosContext>();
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

app.Run();