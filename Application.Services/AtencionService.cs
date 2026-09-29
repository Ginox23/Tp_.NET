using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class AtencionService : IAtencionService
    {
        private readonly IAtencionRepository atencionRepository;
        private readonly IPacienteRepository pacienteRepository;
        private readonly IMedicoRepository medicoRepository;

        public AtencionService(
            IAtencionRepository atencionRepository,
            IPacienteRepository pacienteRepository,
            IMedicoRepository medicoRepository)
        {
            this.atencionRepository = atencionRepository;
            this.pacienteRepository = pacienteRepository;
            this.medicoRepository = medicoRepository;
        }

        public async Task<TurnoDTO> AddAsync(CrearTurnoDTO dto)
        {
            // Buscar el paciente
            var paciente = await pacienteRepository.GetAsync(dto.IdPaciente);

            if (paciente == null)
            {
                throw new ArgumentException(
                    $"No existe un paciente con ID {dto.IdPaciente}.");
            }

            // Buscar el médico por matrícula
            var medico = await medicoRepository.GetAsync(dto.NroMatricula);

            if (medico == null)
            {
                throw new ArgumentException(
                    $"No existe un médico con matrícula {dto.NroMatricula}.");
            }

            // Crear la atención
            var atencion = new Atencion(
                idAtencion: 0,
                fechaAtencion: dto.FechaHora.Date,
                horaAtencion: dto.FechaHora.ToString("HH:mm"),
                nroIngresoAtencion: 1,
                idPaciente: paciente.IdPaciente,
                paciente: paciente,
                idMedico: medico.IdUsuario,
                medico: medico
            );

            // Guardar la atención en la base de datos
            await atencionRepository.AddAsync(atencion);

            // Devolver la atención creada como DTO
            return new TurnoDTO
            {
                IdAtencion = atencion.IdAtencion,
                FechaAtencion = atencion.FechaAtencion,
                HoraAtencion = atencion.HoraAtencion,
                NroIngresoAtencion = atencion.NroIngresoAtencion,
                NombrePaciente = paciente.NombrePaciente,
                ApellidoPaciente = paciente.ApellidoPaciente,
                DniPaciente = paciente.DniPaciente
            };
        }
    }
}
