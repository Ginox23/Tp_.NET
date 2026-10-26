using Data;
using Domain.Model;
using DTOs;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public class MedicoService : IMedicoService
    {
        private readonly IMedicoRepository medicoRepository;
        private readonly IEspecialidadRepository especialidadRepository;

        public MedicoService(IMedicoRepository medicoRepository, IEspecialidadRepository especialidadRepository)
        {
            this.medicoRepository = medicoRepository;
            this.especialidadRepository = especialidadRepository;
        }

        private static MedicoDTO MapToDTO(Medico medico)
        {
            return new MedicoDTO
            {
                NroMatricula = medico.NroMatricula,
                NombreMedico = medico.NombreMedico,
                ApellidoMedico = medico.ApellidoMedico,
                TelefonoMedico = medico.TelefonoMedico,
                IdEspecialidad = medico.IdEspecialidad,
                Especialidad = medico.Especialidad != null ? new EspecialidadDTO
                {
                    IdEspecialidad = medico.Especialidad.IdEspecialidad,
                    NombreEspecialidad = medico.Especialidad.NombreEspecialidad,
                    Description = medico.Especialidad.Description
                } : null
            };
        }

        public async Task<MedicoDTO?> GetAsync(string nroMatricula)
        {
            var medico = await medicoRepository.GetAsync(nroMatricula);
            return medico != null ? MapToDTO(medico) : null;
        }

        public async Task<IEnumerable<MedicoDTO>> GetAllAsync()
        {
            var medicos = await medicoRepository.GetAllAsync();
            return medicos.Select(MapToDTO).ToList();
        }

        public async Task<MedicoDTO> AddAsync(CreateMedicoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreMedico))
                throw new ArgumentException("El nombre del médico es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.ApellidoMedico))
                throw new ArgumentException("El apellido del médico es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.TelefonoMedico))
                throw new ArgumentException("El teléfono del médico es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.NroMatricula) || !Regex.IsMatch(dto.NroMatricula.Trim(), @"^MAT-\d{4}$"))
            {
                throw new ArgumentException("El formato de la matrícula debe ser MAT-XXXX, donde XXXX son 4 números del 0 al 9 (ejemplo: MAT-1001).");
            }

            if (await medicoRepository.MatExistsAsync(dto.NroMatricula.Trim()))
            {
                throw new ArgumentException($"Ya existe un médico registrado con la matrícula '{dto.NroMatricula.Trim()}'.");
            }

            var especialidad = await especialidadRepository.GetAsync(dto.IdEspecialidad);
            if (especialidad == null)
            {
                throw new ArgumentException("La especialidad ingresada no existe en el sistema.");
            }

            var medico = new Medico(
                dto.NroMatricula,
                dto.NombreMedico,
                dto.ApellidoMedico,
                dto.TelefonoMedico,
                especialidad.IdEspecialidad,
                especialidad,
                nombreUsuario: dto.NroMatricula,
                contrasena: BCrypt.Net.BCrypt.HashPassword(dto.NroMatricula)
            );

            await medicoRepository.AddAsync(medico);

            return MapToDTO(medico);
        }

        public async Task<bool> DeleteAsync(string nroMatricula)
        {
            return await medicoRepository.DeleteAsync(nroMatricula);
        }

        public async Task<bool> UpdateAsync(MedicoDTO dto)
        {
            var medicoExistente = await medicoRepository.GetAsync(dto.NroMatricula);
            if (medicoExistente == null)
            {
                return false;
            }

            int idEspecialidad = dto.Especialidad?.IdEspecialidad ?? dto.IdEspecialidad;
            var especialidad = await especialidadRepository.GetAsync(idEspecialidad);
            if (especialidad == null)
            {
                throw new ArgumentException("La especialidad ingresada no existe en el sistema.");
            }

            var medico = new Medico(
                dto.NroMatricula,
                dto.NombreMedico,
                dto.ApellidoMedico,
                dto.TelefonoMedico,
                especialidad.IdEspecialidad,
                especialidad
            );

            return await medicoRepository.UpdateAsync(medico);
        }

        public async Task<IEnumerable<MedicoDTO>> GetByCriteriaAsync(MedicoCriteriaDTO criteriaDTO)
        {
            var criteria = new MedicoCriteria(criteriaDTO.Texto);
            var medicos = await medicoRepository.GetByCriteriaAsync(criteria);
            return medicos.Select(MapToDTO).ToList();
        }
    }
}
