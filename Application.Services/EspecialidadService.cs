using Data;
using Domain.Model;
using DTOs;

namespace Application.Services
{
    public class EspecialidadService : IEspecialidadService
    {
        private readonly IEspecialidadRepository especialidadRepository;

        // Inyectamos el repositorio por el constructor
        public EspecialidadService(IEspecialidadRepository especialidadRepository)
        {
            this.especialidadRepository = especialidadRepository;
        }
        public async Task<IEnumerable<EspecialidadDTO>> GetAllAsync()
        {
            // Usamos la instancia inyectada (en minúscula)
            var especialidades = await especialidadRepository.GetAllAsync();

            return especialidades.Select(especialidad => new EspecialidadDTO
            {
                IdEspecialidad = especialidad.IdEspecialidad,
                NombreEspecialidad = especialidad.NombreEspecialidad,
                Description = especialidad.Description
            }).ToList();
        }
        public async Task<EspecialidadDTO?> GetAsync(int id)
        {
            Especialidad? especialidad = await especialidadRepository.GetAsync(id);

            if (especialidad == null)
                return null;

            return new EspecialidadDTO
            {
                IdEspecialidad = especialidad.IdEspecialidad,
                NombreEspecialidad = especialidad.NombreEspecialidad,
                Description = especialidad.Description
                
            };
        }
        public async Task<EspecialidadDTO> AddAsync(CreateEspecialidadDTO dto)
        {
            Especialidad especialidad = new Especialidad(
                0,
                dto.NombreEspecialidad,
                dto.Description
            );

            await especialidadRepository.AddAsync(especialidad);

            return new EspecialidadDTO
            {
                IdEspecialidad = especialidad.IdEspecialidad,
                NombreEspecialidad = especialidad.NombreEspecialidad,
                Description = especialidad.Description
            };
        }
        public async Task<bool> UpdateAsync(EspecialidadDTO dto)
        {
            Especialidad especialidad = new Especialidad(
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