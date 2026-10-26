using System.Globalization;
using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class PacienteService : IPacienteService
    {
        private static readonly string[] FormatosFecha = { "dd/MM/yyyy", "yyyy-MM-dd", "d/M/yyyy" };
        private readonly IPacienteRepository pacienteRepository;

        public PacienteService(IPacienteRepository pacienteRepository)
        {
            this.pacienteRepository = pacienteRepository;
        }

        private static PacienteDTO MapToDTO(Paciente paciente)
        {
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

        private static DateTime ParseFechaNacimiento(string fechaNacTexto)
        {
            if (DateTime.TryParseExact(fechaNacTexto.Trim(), FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                return parsed;
            }

            if (DateTime.TryParse(fechaNacTexto.Trim(), out parsed))
            {
                return parsed;
            }

            throw new ArgumentException("El formato de fecha de nacimiento no es válido. Use dd/MM/yyyy.", nameof(fechaNacTexto));
        }

        public async Task<PacienteDTO> AddAsync(PacienteCreacionDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Contrasena))
            {
                throw new ArgumentException("La contraseña no puede ser vacía.");
            }

            if (await pacienteRepository.EmailExistsAsync(dto.EmailPaciente))
            {
                throw new ArgumentException($"Ya existe un paciente con el Email '{dto.EmailPaciente}'.");
            }

            if (await pacienteRepository.DniExistsAsync(dto.DniPaciente))
            {
                throw new ArgumentException($"Ya existe un paciente con el DNI '{dto.DniPaciente}'.");
            }

            var fechaNacParsed = ParseFechaNacimiento(dto.FechaNacPaciente);
            var fechaAlta = DateTime.Now;
            string hashContrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);

            var paciente = new Paciente(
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
            return MapToDTO(paciente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await pacienteRepository.DeleteAsync(id);
        }

        public async Task<PacienteDTO?> GetAsync(int id)
        {
            var paciente = await pacienteRepository.GetAsync(id);
            return paciente != null ? MapToDTO(paciente) : null;
        }

        public async Task<IEnumerable<PacienteDTO>> GetAllAsync()
        {
            var pacientes = await pacienteRepository.GetAllAsync();
            return pacientes.Select(MapToDTO).ToList();
        }

        public async Task<bool> UpdateAsync(PacienteDTO dto)
        {
            if (await pacienteRepository.EmailExistsAsync(dto.EmailPaciente, dto.IdPaciente))
            {
                throw new ArgumentException($"Ya existe otro paciente con el Email '{dto.EmailPaciente}'.");
            }

            if (await pacienteRepository.DniExistsAsync(dto.DniPaciente, dto.IdPaciente))
            {
                throw new ArgumentException($"Ya existe otro paciente con DNI: '{dto.DniPaciente}'.");
            }

            var existing = await pacienteRepository.GetAsync(dto.IdPaciente);
            if (existing == null)
            {
                return false;
            }

            var fechaNacParsed = ParseFechaNacimiento(dto.FechaNacPaciente);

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
            return pacientes.Select(MapToDTO).ToList();
        }
    }
}
