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

            if (context.Usuarios.Any() || context.Especialidades.Any())
            {
                return;
            }

            // 1. Crear Especialidades (pasando 0 en el id para que SQL Server genere el IDENTITY)
            var cardiologia = new Especialidad(0, "Cardiología", "Atención cardiovascular integral");
            var pediatria = new Especialidad(0, "Pediatría", "Atención médica infantil");

            context.Especialidades.AddRange(cardiologia, pediatria);
            context.SaveChanges();

            // 2. Crear un Médico (idUsuario en minúscula)
            var medico = new Medico(
                nombreUsuario: "medico1",
                contrasena: "123456",
                nroMatricula: "MAT-1001",
                nombreMedico: "Carlos",
                apellidoMedico: "Gómez",
                telefonoMedico: "1122334455",
                idEspecialidad: cardiologia.IdEspecialidad,
                especialidad: cardiologia
            );

            // 3. Crear un Paciente
            var paciente = new Paciente(
                nombreUsuario: "paciente1",
                contrasena: "123456",
                nombrePaciente: "Juan",
                apellidoPaciente: "Pérez",
                direccionPaciente: "Calle Falsa 123",
                telefonoPaciente: "5544332211",
                emailPaciente: "juan.perez@email.com",
                fechaNacPaciente: new DateTime(1990, 5, 15),
                dniPaciente: "35123456",
                fechaAltaPaciente: DateTime.Now
            );

            context.Usuarios.AddRange(medico, paciente);
            context.SaveChanges();
        }
    }
}