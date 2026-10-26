using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class EspecialidadService : IEspecialidadService
    {
        private readonly IEspecialidadRepository especialidadRepository;

        public EspecialidadService(IEspecialidadRepository especialidadRepository)
        {
            this.especialidadRepository = especialidadRepository;
        }

        private static EspecialidadDTO MapToDTO(Especialidad especialidad)
        {
            return new EspecialidadDTO
            {
                IdEspecialidad = especialidad.IdEspecialidad,
                NombreEspecialidad = especialidad.NombreEspecialidad,
                Description = especialidad.Description
            };
        }

        public async Task<IEnumerable<EspecialidadDTO>> GetAllAsync()
        {
            var especialidades = await especialidadRepository.GetAllAsync();
            return especialidades.Select(MapToDTO).ToList();
        }

        public async Task<EspecialidadDTO?> GetAsync(int id)
        {
            var especialidad = await especialidadRepository.GetAsync(id);
            return especialidad != null ? MapToDTO(especialidad) : null;
        }

        public async Task<EspecialidadDTO> AddAsync(CreateEspecialidadDTO dto)
        {
            var todas = await especialidadRepository.GetAllAsync();
            if (todas.Any(e => e.NombreEspecialidad.Equals(dto.NombreEspecialidad.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException($"Ya existe una especialidad con el nombre '{dto.NombreEspecialidad.Trim()}'.");
            }

            var especialidad = new Especialidad(
                0,
                dto.NombreEspecialidad.Trim(),
                dto.Description.Trim()
            );

            await especialidadRepository.AddAsync(especialidad);
            return MapToDTO(especialidad);
        }

        public async Task<bool> UpdateAsync(EspecialidadDTO dto)
        {
            var especialidad = new Especialidad(
                dto.IdEspecialidad,
                dto.NombreEspecialidad,
                dto.Description
            );

            return await especialidadRepository.UpdateAsync(especialidad);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await especialidadRepository.DeleteAsync(id);
        }
    }
}
