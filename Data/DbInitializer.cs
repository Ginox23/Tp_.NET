using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public static class DbInitializer
    {
        public static void Initialize(TurnosMedicosContext context)
        {
            context.Database.Migrate();

            // Garantizar columnas requeridas en Usuarios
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

            // 1. Especialidades
            var especialidadesNombres = new[]
            {
                ("Cardiología", "Atención cardiovascular integral y estudios diagnósticos"),
                ("Pediatría", "Atención médica preventiva y clínica infantil"),
                ("Traumatología", "Diagnóstico y tratamiento de lesiones óseas y articulares"),
                ("Dermatología", "Cuidado, diagnóstico y tratamiento de afecciones de la piel"),
                ("Neurología", "Evaluación clínica de patologías del sistema nervioso"),
                ("Oftalmología", "Salud visual, control refractivo y patologías oculares")
            };

            foreach (var (nombre, desc) in especialidadesNombres)
            {
                if (!context.Especialidades.Any(e => e.NombreEspecialidad == nombre))
                {
                    context.Especialidades.Add(new Especialidad(0, nombre, desc));
                }
            }
            context.SaveChanges();

            var cardio = context.Especialidades.First(e => e.NombreEspecialidad == "Cardiología");
            var pedia = context.Especialidades.First(e => e.NombreEspecialidad == "Pediatría");
            var trauma = context.Especialidades.First(e => e.NombreEspecialidad == "Traumatología");
            var derma = context.Especialidades.First(e => e.NombreEspecialidad == "Dermatología");

            string defaultHash = BCrypt.Net.BCrypt.HashPassword("123456");

            // 2. Administrador
            if (!context.Usuarios.Any(u => u.NombreUsuario == "admin"))
            {
                var admin = new Administrador("admin", defaultHash, "Admin", "Sistema", "3415550000");
                context.Usuarios.Add(admin);
                context.SaveChanges();
            }

            // 3. Médicos
            var medicosSeed = new[]
            {
                ("MAT-1234", "Carlos", "Gómez", "3415551111", cardio),
                ("MAT-2001", "María", "Fernández", "3415552222", pedia),
                ("MAT-2002", "Roberto", "Sánchez", "3415553333", trauma),
                ("MAT-2003", "Laura", "Benítez", "3415554444", derma)
            };

            foreach (var (matricula, nom, ape, tel, esp) in medicosSeed)
            {
                if (!context.Medicos.Any(m => m.NroMatricula == matricula))
                {
                    var medico = new Medico(
                        nombreUsuario: matricula,
                        contrasena: defaultHash,
                        nroMatricula: matricula,
                        nombreMedico: nom,
                        apellidoMedico: ape,
                        telefonoMedico: tel,
                        idEspecialidad: esp.IdEspecialidad,
                        especialidad: esp
                    );
                    context.Medicos.Add(medico);
                }
            }
            context.SaveChanges();

            // 4. Pacientes
            var pacientesSeed = new[]
            {
                ("12345678", "Juan", "Pérez", "Av. Pellegrini 1520", "3416111111", "juan.perez@email.com", new DateTime(1988, 5, 12)),
                ("23456789", "Ana", "Torres", "Bv. Oroño 840", "3416222222", "ana.torres@email.com", new DateTime(1995, 8, 24)),
                ("34567890", "Lucas", "Díaz", "Cordoba 2100", "3416333333", "lucas.diaz@email.com", new DateTime(2001, 11, 3)),
                ("45678901", "Sofía", "Martínez", "Santa Fe 1340", "3416444444", "sofia.martinez@email.com", new DateTime(1992, 2, 18))
            };

            foreach (var (dni, nom, ape, dir, tel, mail, fnac) in pacientesSeed)
            {
                if (!context.Pacientes.Any(p => p.DniPaciente == dni))
                {
                    var pac = new Paciente(
                        nombreUsuario: dni,
                        contrasena: defaultHash,
                        nombrePaciente: nom,
                        apellidoPaciente: ape,
                        direccionPaciente: dir,
                        telefonoPaciente: tel,
                        emailPaciente: mail,
                        fechaNacPaciente: fnac,
                        dniPaciente: dni,
                        fechaAltaPaciente: DateTime.Now.AddMonths(-6)
                    );
                    context.Pacientes.Add(pac);
                }
            }
            context.SaveChanges();

            // 5. Usuarios pendientes para probar aprobaciones
            if (!context.Usuarios.Any(u => u.NombreUsuario == "paciente_pendiente"))
            {
                var pendPac = new Paciente(
                    nombreUsuario: "paciente_pendiente",
                    contrasena: defaultHash,
                    nombrePaciente: "Martín",
                    apellidoPaciente: "Ríos",
                    direccionPaciente: "Mitre 450",
                    telefonoPaciente: "3416999888",
                    emailPaciente: "martin.rios@email.com",
                    fechaNacPaciente: new DateTime(1999, 10, 10),
                    dniPaciente: "99887766",
                    fechaAltaPaciente: DateTime.Now
                );
                pendPac.Desactivar();
                context.Usuarios.Add(pendPac);
                context.SaveChanges();
            }

            // 6. Atenciones y Detalles
            if (!context.Atenciones.Any())
            {
                var pac1 = context.Pacientes.First(p => p.DniPaciente == "12345678");
                var pac2 = context.Pacientes.First(p => p.DniPaciente == "23456789");
                var pac3 = context.Pacientes.First(p => p.DniPaciente == "34567890");
                var pac4 = context.Pacientes.First(p => p.DniPaciente == "45678901");

                var med1 = context.Medicos.First(m => m.NroMatricula == "MAT-1234"); // Cardio
                var med2 = context.Medicos.First(m => m.NroMatricula == "MAT-2001"); // Pedia
                var med3 = context.Medicos.First(m => m.NroMatricula == "MAT-2002"); // Trauma
                var med4 = context.Medicos.First(m => m.NroMatricula == "MAT-2003"); // Derma

                var hoy = DateTime.Today;

                var atencionesList = new List<Atencion>
                {
                    // Atenciones Pasadas (Confirmadas)
                    new Atencion(0, hoy.AddDays(-20), "09:00", 101, pac1.IdUsuario, pac1, med1.IdUsuario, med1, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-18), "10:30", 102, pac2.IdUsuario, pac2, med1.IdUsuario, med1, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-15), "11:00", 103, pac3.IdUsuario, pac3, med2.IdUsuario, med2, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-12), "14:00", 104, pac4.IdUsuario, pac4, med3.IdUsuario, med3, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-10), "08:30", 105, pac1.IdUsuario, pac1, med4.IdUsuario, med4, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-8),  "16:00", 106, pac2.IdUsuario, pac2, med2.IdUsuario, med2, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-6),  "09:30", 107, pac3.IdUsuario, pac3, med1.IdUsuario, med1, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-5),  "10:00", 108, pac4.IdUsuario, pac4, med3.IdUsuario, med3, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-3),  "11:30", 109, pac1.IdUsuario, pac1, med2.IdUsuario, med2, EstadoAtencion.CONFIRMADA),
                    new Atencion(0, hoy.AddDays(-2),  "15:00", 110, pac2.IdUsuario, pac2, med4.IdUsuario, med4, EstadoAtencion.CONFIRMADA),

                    // Atenciones Canceladas
                    new Atencion(0, hoy.AddDays(-14), "17:00", 111, pac3.IdUsuario, pac3, med1.IdUsuario, med1, EstadoAtencion.CANCELADA),
                    new Atencion(0, hoy.AddDays(-7),  "12:00", 112, pac4.IdUsuario, pac4, med2.IdUsuario, med2, EstadoAtencion.CANCELADA),
                    new Atencion(0, hoy.AddDays(-1),  "18:00", 113, pac1.IdUsuario, pac1, med3.IdUsuario, med3, EstadoAtencion.CANCELADA),

                    // Atenciones Futuras / Pendientes
                    new Atencion(0, hoy.AddDays(1),   "09:00", 114, pac1.IdUsuario, pac1, med1.IdUsuario, med1, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(2),   "10:30", 115, pac2.IdUsuario, pac2, med2.IdUsuario, med2, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(3),   "11:00", 116, pac3.IdUsuario, pac3, med3.IdUsuario, med3, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(4),   "14:00", 117, pac4.IdUsuario, pac4, med4.IdUsuario, med4, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(5),   "15:30", 118, pac1.IdUsuario, pac1, med2.IdUsuario, med2, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(7),   "08:30", 119, pac2.IdUsuario, pac2, med1.IdUsuario, med1, EstadoAtencion.PENDIENTE),
                    new Atencion(0, hoy.AddDays(10),  "16:00", 120, pac3.IdUsuario, pac3, med3.IdUsuario, med3, EstadoAtencion.PENDIENTE)
                };

                context.Atenciones.AddRange(atencionesList);
                context.SaveChanges();

                // Detalles de Atención para las atenciones confirmadas
                var atencionesConfirmadas = context.Atenciones.Where(a => a.Estado == EstadoAtencion.CONFIRMADA).ToList();

                var detallesSeed = new List<DetalleAtencion>();
                foreach (var at in atencionesConfirmadas)
                {
                    detallesSeed.Add(new DetalleAtencion(
                        0,
                        at.IdAtencion,
                        at,
                        "Consulta Médica Especializada",
                        1,
                        12000m
                    ));

                    if (at.IdMedico == med1.IdUsuario)
                    {
                        detallesSeed.Add(new DetalleAtencion(
                            0,
                            at.IdAtencion,
                            at,
                            "Electrocardiograma de reposo de 12 derivaciones",
                            1,
                            15000m
                        ));
                    }
                    else if (at.IdMedico == med3.IdUsuario)
                    {
                        detallesSeed.Add(new DetalleAtencion(
                            0,
                            at.IdAtencion,
                            at,
                            "Placa Radiográfica con informe traumatológico",
                            2,
                            9000m
                        ));
                    }
                    else if (at.IdMedico == med4.IdUsuario)
                    {
                        detallesSeed.Add(new DetalleAtencion(
                            0,
                            at.IdAtencion,
                            at,
                            "Dermatoscopía digitalizada de lesiones",
                            1,
                            18000m
                        ));
                    }
                }

                context.Set<DetalleAtencion>().AddRange(detallesSeed);
                context.SaveChanges();
            }
        }
    }
}
