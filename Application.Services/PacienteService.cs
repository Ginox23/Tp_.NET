using System.Globalization;
using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class PacienteService : IPacienteService
    {
        private readonly IPacienteRepository pacienteRepository;

        public PacienteService(IPacienteRepository pacienteRepository)
        {
            this.pacienteRepository = pacienteRepository;
        }

        public async Task<PacienteDTO> AddAsync(PacienteCreacionDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Contrasena))
            {
                throw new ArgumentException("La contraseña no puede ser vacía.");
            }

            // Validar que el email no esté duplicado
            if (await pacienteRepository.EmailExistsAsync(dto.EmailPaciente))
            {
                throw new ArgumentException($"Ya existe un paciente con el Email '{dto.EmailPaciente}'.");
            }
            // Validar que el DNI no esté duplicado
            if (await pacienteRepository.DniExistsAsync(dto.DniPaciente))
            {
                throw new ArgumentException($"Ya existe un paciente con el DNI '{dto.DniPaciente}'.");
            }

            if (!DateTime.TryParseExact(dto.FechaNacPaciente, new[] { "dd/MM/yyyy", "yyyy-MM-dd", "d/M/yyyy" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaNacParsed))
            {
                if (!DateTime.TryParse(dto.FechaNacPaciente, out fechaNacParsed))
                {
                    throw new ArgumentException("El formato de fecha de nacimiento no es válido. Use dd/MM/yyyy.", nameof(dto.FechaNacPaciente));
                }
            }

            var fechaAlta = DateTime.Now;
            string hashContrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);
            Paciente paciente = new Paciente(
                nombrePaciente: dto.NombrePaciente,
                apellidoPaciente: dto.ApellidoPaciente,
                direccionPaciente: dto.DireccionPaciente,
                telefonoPaciente: dto.TelefonoPaciente,
                emailPaciente: dto.EmailPaciente,
                fechaNacPaciente: fechaNacParsed,
                dniPaciente: dto.DniPaciente,
                fechaAltaPaciente: fechaAlta,
                idPaciente: 0,
                nombreUsuario: dto.DniPaciente,
                contrasena: hashContrasena
            );
            await pacienteRepository.AddAsync(paciente);

            // Retornar el DTO completo con las fechas formateadas
            return new PacienteDTO
            {
                IdPaciente = paciente.IdPaciente,
                NombrePaciente = paciente.NombrePaciente,
                ApellidoPaciente = paciente.ApellidoPaciente,
                DireccionPaciente = paciente.DireccionPaciente,
                TelefonoPaciente = paciente.TelefonoPaciente,
                EmailPaciente = paciente.EmailPaciente,
                FechaNacPaciente = paciente.FechaNacPaciente.ToString("dd/MM/yyyy"),
                DniPaciente = paciente.DniPaciente,
                FechaAltaPaciente = paciente.FechaAltaPaciente.ToString("dd/MM/yyyy")
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await pacienteRepository.DeleteAsync(id);
        }

        public async Task<PacienteDTO?> GetAsync(int id)
        {
            Paciente? paciente = await pacienteRepository.GetAsync(id);

            if (paciente == null)
                return null;

            return new PacienteDTO
            {
                IdPaciente = paciente.IdPaciente,
                NombrePaciente = paciente.NombrePaciente,
                ApellidoPaciente = paciente.ApellidoPaciente,
                DireccionPaciente = paciente.DireccionPaciente,
                TelefonoPaciente = paciente.TelefonoPaciente,
                EmailPaciente = paciente.EmailPaciente,
                FechaNacPaciente = paciente.FechaNacPaciente.ToString("dd/MM/yyyy"),
                DniPaciente = paciente.DniPaciente,
                FechaAltaPaciente = paciente.FechaAltaPaciente.ToString("dd/MM/yyyy")
            };
        }

        public async Task<IEnumerable<PacienteDTO>> GetAllAsync()
        {
            var pacientes = await pacienteRepository.GetAllAsync();

            return pacientes.Select(paciente => new PacienteDTO
            {
                IdPaciente = paciente.IdPaciente,
                NombrePaciente = paciente.NombrePaciente,
                ApellidoPaciente = paciente.ApellidoPaciente,
                DireccionPaciente = paciente.DireccionPaciente,
                TelefonoPaciente = paciente.TelefonoPaciente,
                EmailPaciente = paciente.EmailPaciente,
                FechaNacPaciente = paciente.FechaNacPaciente.ToString("dd/MM/yyyy"),
                DniPaciente = paciente.DniPaciente,
                FechaAltaPaciente = paciente.FechaAltaPaciente.ToString("dd/MM/yyyy"),
            }).ToList();
        }

        public async Task<bool> UpdateAsync(PacienteDTO dto)
        {
            // Validar que el email no esté duplicado (excluyendo el paciente actual)
            if (await pacienteRepository.EmailExistsAsync(dto.EmailPaciente, dto.IdPaciente))
            {
                throw new ArgumentException($"Ya existe otro paciente con el Email '{dto.EmailPaciente}'.");
            }
            if(await pacienteRepository.DniExistsAsync(dto.DniPaciente, dto.IdPaciente))
            {
                throw new ArgumentException($"Ya existe otro paciente con DNI: '{dto.DniPaciente}'.");
            }

            var existing = await pacienteRepository.GetAsync(dto.IdPaciente);
            if (existing == null)
                return false;

            DateTime fechaNacParsed = DateTime.Parse(dto.FechaNacPaciente);

            var paciente = new Paciente(
                nombrePaciente: dto.NombrePaciente,
                apellidoPaciente: dto.ApellidoPaciente,
                direccionPaciente: dto.DireccionPaciente,
                telefonoPaciente: dto.TelefonoPaciente,
                emailPaciente: dto.EmailPaciente,
                fechaNacPaciente: fechaNacParsed,
                dniPaciente: dto.DniPaciente,
                fechaAltaPaciente: existing.FechaAltaPaciente,
                idPaciente: dto.IdPaciente
            );

            return await pacienteRepository.UpdateAsync(paciente);
        }

        public async Task<IEnumerable<PacienteDTO>> GetByCriteriaAsync(PacienteCriteriaDTO criteriaDTO)
        {
            var criteria = new PacienteCriteria(criteriaDTO.Texto);
            var pacientes = await pacienteRepository.GetByCriteriaAsync(criteria);

            return pacientes.Select(c => new PacienteDTO
            {
                IdPaciente = c.IdPaciente,
                NombrePaciente = c.NombrePaciente,
                ApellidoPaciente = c.ApellidoPaciente,
                DireccionPaciente = c.DireccionPaciente,
                TelefonoPaciente = c.TelefonoPaciente,
                EmailPaciente = c.EmailPaciente,
                FechaNacPaciente = c.FechaNacPaciente.ToString("dd/MM/yyyy"),
                DniPaciente = c.DniPaciente,
                FechaAltaPaciente = c.FechaAltaPaciente.ToString("dd/MM/yyyy")
            });
        }
    }
}