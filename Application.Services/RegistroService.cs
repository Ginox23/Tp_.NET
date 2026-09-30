using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Domain.Model;
using DTOs;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class RegistroService : IRegistroService
    {
        private readonly TurnosMedicosContext _context;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMedicoRepository _medicoRepository;

        public RegistroService(
            TurnosMedicosContext context,
            IPacienteRepository pacienteRepository,
            IMedicoRepository medicoRepository)
        {
            _context = context;
            _pacienteRepository = pacienteRepository;
            _medicoRepository = medicoRepository;
        }

        public async Task RegistrarPacienteAsync(RegistrarPacienteDTO dto)
        {
            // Verificamos que el nombre de usuario no esté utilizado.
            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == dto.NombreUsuario);

            if (usuarioExiste)
            {
                throw new InvalidOperationException(
                    "El nombre de usuario ya está registrado.");
            }

            // Verificamos que el DNI no esté utilizado.
            if (await _pacienteRepository.DniExistsAsync(dto.Dni))
            {
                throw new InvalidOperationException(
                    "El DNI ya está registrado.");
            }

            // Verificamos que el email no esté utilizado.
            if (await _pacienteRepository.EmailExistsAsync(dto.Email))
            {
                throw new InvalidOperationException(
                    "El email ya está registrado.");
            }

            // Creamos el paciente.
            var paciente = new Paciente(
                nombrePaciente: dto.Nombre,
                apellidoPaciente: dto.Apellido,
                direccionPaciente: dto.Direccion,
                telefonoPaciente: dto.Telefono,
                emailPaciente: dto.Email,
                fechaNacPaciente: dto.FechaNacimiento,
                dniPaciente: dto.Dni,
                fechaAltaPaciente: DateTime.Now,
                nombreUsuario: dto.NombreUsuario,
                contrasena: BCrypt.Net.BCrypt.HashPassword(dto.Contrasena)
            );

            // Todo paciente registrado queda pendiente de aprobación.
            paciente.Desactivar();

            await _pacienteRepository.AddAsync(paciente);
        }

        public async Task RegistrarMedicoAsync(RegistrarMedicoDTO dto)
        {
            // Verificamos que el nombre de usuario no esté utilizado.
            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.NombreUsuario == dto.NombreUsuario);

            if (usuarioExiste)
            {
                throw new InvalidOperationException(
                    "El nombre de usuario ya está registrado.");
            }

            // Verificamos que la matrícula no esté utilizada.
            if (await _medicoRepository.MatExistsAsync(dto.NroMatricula))
            {
                throw new InvalidOperationException(
                    "La matrícula ya está registrada.");
            }

            // Buscamos la especialidad.
            var especialidad = await _context.Especialidades
                .FirstOrDefaultAsync(e => e.IdEspecialidad == dto.IdEspecialidad);

            if (especialidad == null)
            {
                throw new InvalidOperationException(
                    "La especialidad seleccionada no existe.");
            }

            // Creamos el médico.
            var medico = new Medico(
                nroMatricula: dto.NroMatricula,
                nombreMedico: dto.Nombre,
                apellidoMedico: dto.Apellido,
                telefonoMedico: dto.Telefono,
                idEspecialidad: dto.IdEspecialidad,
                especialidad: especialidad,
                nombreUsuario: dto.NombreUsuario,
                contrasena: BCrypt.Net.BCrypt.HashPassword(dto.Contrasena)
            );

            // Todo médico registrado queda pendiente de aprobación.
            medico.Desactivar();

            await _medicoRepository.AddAsync(medico);
        }
    }
}