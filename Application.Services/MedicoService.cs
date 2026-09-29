using Data;
using Domain.Model;
using DTOs;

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

        public async Task<MedicoDTO?> GetAsync(string nroMatricula)
        {
            Medico? medico = await medicoRepository.GetAsync(nroMatricula);

            if (medico == null)
                return null;

            return new MedicoDTO
            {
                NroMatricula = medico.NroMatricula,
                NombreMedico = medico.NombreMedico,
                ApellidoMedico = medico.ApellidoMedico,
                TelefonoMedico = medico.TelefonoMedico,
                IdEspecialidad = medico.IdEspecialidad,
                Especialidad = new EspecialidadDTO
                {
                    IdEspecialidad = medico.Especialidad!.IdEspecialidad,
                    NombreEspecialidad = medico.Especialidad.NombreEspecialidad,
                    Description = medico.Especialidad.Description
                }
            };
        }

        public async Task<IEnumerable<MedicoDTO>> GetAllAsync()
        {
            var medicos = await medicoRepository.GetAllAsync();

            return medicos.Select(medico => new MedicoDTO
            {
                NroMatricula = medico.NroMatricula,
                NombreMedico = medico.NombreMedico,
                ApellidoMedico = medico.ApellidoMedico,
                TelefonoMedico = medico.TelefonoMedico,
                IdEspecialidad = medico.IdEspecialidad,
                Especialidad = new EspecialidadDTO
                {
                    IdEspecialidad = medico.Especialidad!.IdEspecialidad,
                    NombreEspecialidad = medico.Especialidad.NombreEspecialidad,
                    Description = medico.Especialidad.Description
                }
            }).ToList();
        }
        public async Task<MedicoDTO> AddAsync(CreateMedicoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NombreMedico))
                throw new ArgumentException("El nombre del médico es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.ApellidoMedico))
                throw new ArgumentException("El apellido del médico es obligatorio.");
            if (string.IsNullOrWhiteSpace(dto.TelefonoMedico))
                throw new ArgumentException("El teléfono del médico es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.NroMatricula) || !System.Text.RegularExpressions.Regex.IsMatch(dto.NroMatricula.Trim(), @"^MAT-\d{4}$"))
            {
                throw new ArgumentException("El formato de la matrícula debe ser MAT-XXXX, donde XXXX son 4 números del 0 al 9 (ejemplo: MAT-1001).");
            }

            // valido que la matricula no este duplicada
            if (await medicoRepository.MatExistsAsync(dto.NroMatricula.Trim()))
            {
                throw new ArgumentException($"Ya existe un médico registrado con la matrícula '{dto.NroMatricula.Trim()}'.");
            }

            // valido que la especialidad exista en la BD
            var especialidades = await especialidadRepository.GetAllAsync();
            var especialidad = especialidades.FirstOrDefault(e => e.IdEspecialidad == dto.IdEspecialidad);
            if (especialidad == null)
            {
                throw new ArgumentException("La especialidad ingresada no existe en el sistema.");
            }
            Medico medico = new Medico(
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

            // Retornar el DTO completo
            return new MedicoDTO
            {
                NroMatricula = medico.NroMatricula,
                NombreMedico = medico.NombreMedico,
                ApellidoMedico = medico.ApellidoMedico,
                TelefonoMedico = medico.TelefonoMedico,
                IdEspecialidad = medico.IdEspecialidad,
                Especialidad = new EspecialidadDTO
                {
                    IdEspecialidad = especialidad.IdEspecialidad,
                    NombreEspecialidad = especialidad.NombreEspecialidad,
                    Description = especialidad.Description
                }
            };
        }

        public async Task<bool> DeleteAsync(string nroMatricula)
        {
            return await medicoRepository.DeleteAsync(nroMatricula);
        }

        public async Task<bool> UpdateAsync(MedicoDTO dto)
        {
            // 1. Validar que el médico a modificar exista en la BD
            var medicoExistente = await medicoRepository.GetAsync(dto.NroMatricula);
            if (medicoExistente == null)
            {
                return false; // Esto hará que el endpoint devuelva error 404 NotFound
            }

            // 2. Validar que la especialidad ingresada exista
            var especialidades = await especialidadRepository.GetAllAsync();
            var especialidadModel = especialidades.FirstOrDefault(e => e.IdEspecialidad == dto.Especialidad.IdEspecialidad);
            if (especialidadModel == null)
            {
                throw new ArgumentException("La especialidad ingresada no existe en el sistema.");
            }

            var especialidad = new Especialidad(especialidadModel.IdEspecialidad, especialidadModel.NombreEspecialidad, especialidadModel.Description);

            var medico = new Medico(
                dto.NroMatricula,
                dto.NombreMedico,
                dto.ApellidoMedico,
                dto.TelefonoMedico,
                especialidadModel.IdEspecialidad,
                especialidad
            );

            return await medicoRepository.UpdateAsync(medico);
        }
        public async Task<IEnumerable<MedicoDTO>> GetByCriteriaAsync(MedicoCriteriaDTO criteriaDTO)
        {
            var criteria = new MedicoCriteria(criteriaDTO.Texto);
            var medicos = await medicoRepository.GetByCriteriaAsync(criteria);

            return medicos.Select(m => new MedicoDTO
            {
                NroMatricula = m.NroMatricula,
                NombreMedico = m.NombreMedico,
                ApellidoMedico = m.ApellidoMedico,
                TelefonoMedico = m.TelefonoMedico,
                IdEspecialidad = m.IdEspecialidad,
                Especialidad = new EspecialidadDTO
                {
                    IdEspecialidad = m.Especialidad.IdEspecialidad,
                    NombreEspecialidad = m.Especialidad.NombreEspecialidad,
                    Description = m.Especialidad.Description
                }
            }).ToList();
        }
    }
}