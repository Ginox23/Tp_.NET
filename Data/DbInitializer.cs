using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public static class DbInitializer
    {
        public static void Initialize(TurnosMedicosContext context)
        {
            context.Database.Migrate();

            // Garantizar que las columnas unificadas y de estado existan en la tabla Usuarios
            context.Database.ExecuteSqlRaw(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Usuarios') AND name = 'Nombre')
                    ALTER TABLE Usuarios ADD Nombre NVARCHAR(100) NOT NULL DEFAULT '';
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Usuarios') AND name = 'Apellido')
                    ALTER TABLE Usuarios ADD Apellido NVARCHAR(100) NOT NULL DEFAULT '';
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Usuarios') AND name = 'Telefono')
                    ALTER TABLE Usuarios ADD Telefono NVARCHAR(30) NOT NULL DEFAULT '';
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Usuarios') AND name = 'Activo')
                    ALTER TABLE Usuarios ADD Activo BIT NOT NULL DEFAULT 1;
            ");

            // 1. Crear Especialidades si no existen
            if (!context.Especialidades.Any())
            {
                var cardiologia = new Especialidad(0, "Cardiología", "Atención cardiovascular integral");
                var pediatria = new Especialidad(0, "Pediatría", "Atención médica infantil");

                context.Especialidades.AddRange(cardiologia, pediatria);
                context.SaveChanges();
            }

            var espCardio = context.Especialidades.FirstOrDefault(e => e.NombreEspecialidad.Contains("Cardio"))
                         ?? context.Especialidades.FirstOrDefault();

            // 2. Crear un Administrador si no existe (prioridad para que el acceso admin nunca falle)
            if (!context.Usuarios.Any(u => u.NombreUsuario == "admin"))
            {
                var admin = new Administrador("admin", BCrypt.Net.BCrypt.HashPassword("123456"), "Admin", "Sistema", "0000000000");
                context.Usuarios.Add(admin);
                context.SaveChanges();
            }

            // 3. Crear un Medico si no existe
            if (!context.Medicos.Any(m => m.NombreUsuario == "MAT-1234") && espCardio != null)
            {
                var medico = new Medico(
                    nombreUsuario: "MAT-1234",
                    contrasena: BCrypt.Net.BCrypt.HashPassword("123456"),
                    nroMatricula: "MAT-1234",
                    nombreMedico: "Carlos",
                    apellidoMedico: "Gomez",
                    telefonoMedico: "1122334455",
                    idEspecialidad: espCardio.IdEspecialidad,
                    especialidad: espCardio
                );
                context.Medicos.Add(medico);
                context.SaveChanges();
            }

            // 4. Crear un Paciente si no existe
            if (!context.Pacientes.Any(p => p.NombreUsuario == "12345678"))
            {
                var paciente = new Paciente(
                    nombreUsuario: "12345678",
                    contrasena: BCrypt.Net.BCrypt.HashPassword("123456"),
                    nombrePaciente: "Juan",
                    apellidoPaciente: "Perez",
                    direccionPaciente: "Calle Falsa 123",
                    telefonoPaciente: "5544332211",
                    emailPaciente: "juan.perez@email.com",
                    fechaNacPaciente: new DateTime(1990, 5, 15),
                    dniPaciente: "12345678",
                    fechaAltaPaciente: DateTime.Now
                );
                context.Pacientes.Add(paciente);
                context.SaveChanges();
            }
        }
    }
}
