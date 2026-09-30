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
            // Verificar que el turno sea futuro
            if (dto.FechaHora <= DateTime.Now)
            {
                throw new ArgumentException(
                    "La fecha y hora del turno debe ser futura.");
            }

            // Verificar que el médico no tenga otro turno en ese horario
            string horaAtencion = dto.FechaHora.ToString("HH:mm");

            bool turnoOcupado = await atencionRepository.ExisteTurnoAsync(
                medico.IdUsuario,
                dto.FechaHora.Date,
                horaAtencion);

            if (turnoOcupado)
            {
                throw new ArgumentException(
                    "El médico ya tiene un turno asignado para esa fecha y hora.");
            }
            int nroIngreso = await atencionRepository.ObtenerProximoNroIngresoAsync();

            // Crear la atención
            var atencion = new Atencion(
                idAtencion: 0,
                fechaAtencion: dto.FechaHora.Date,
                horaAtencion: dto.FechaHora.ToString("HH:mm"),
                nroIngresoAtencion: nroIngreso,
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
                DniPaciente = paciente.DniPaciente,
                Estado = atencion.Estado.ToString(),
            };
        }
        public async Task ConfirmarAsync(int idAtencion)
        {
            var atencion = await atencionRepository.GetAsync(idAtencion);
            if(atencion == null)
            {
                throw new ArgumentException($"No existe una atención con ID {idAtencion}.");
            }
            if(atencion.Estado != EstadoAtencion.PENDIENTE)
            {
                throw new InvalidOperationException($"La atención con ID {idAtencion} no está pendiente y no puede ser confirmada.");
            }
            atencion.SetEstado(EstadoAtencion.CONFIRMADA);
            await atencionRepository.UpdateAsync(atencion);
        }
        public async Task CancelarAsync(int idAtencion)
        {
            var atencion = await atencionRepository.GetAsync(idAtencion);
            if(atencion == null)
            {
                throw new ArgumentException($"No existe una atención con ID {idAtencion}.");
            }
            if(atencion.Estado != EstadoAtencion.PENDIENTE)
            {
                throw new InvalidOperationException($"La atención con ID {idAtencion} no está pendiente y no puede ser cancelada.");
            }
            atencion.SetEstado(EstadoAtencion.CANCELADA);
            await atencionRepository.UpdateAsync(atencion);
        }
    }
}
