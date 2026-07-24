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
                NombreEspecialidad = especialidad.NombreEspecialidad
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
                NombreEspecialidad = especialidad.NombreEspecialidad
            };
        }
        public async Task<EspecialidadDTO> AddAsync(EspecialidadDTO dto)
        {
            var especialidades = await especialidadRepository.GetAllAsync();

            int nuevoId = especialidades.Any()
                ? especialidades.Max(e => e.IdEspecialidad) + 1
                : 1;

            Especialidad especialidad = new Especialidad(
                nuevoId,
                dto.NombreEspecialidad
            );

            await especialidadRepository.AddAsync(especialidad);

            return new EspecialidadDTO
            {
                IdEspecialidad = especialidad.IdEspecialidad,
                NombreEspecialidad = especialidad.NombreEspecialidad
            };
        }
        public async Task<bool> UpdateAsync(EspecialidadDTO dto)
        {
            Especialidad especialidad = new Especialidad(
                dto.IdEspecialidad,
                dto.NombreEspecialidad
            );

            return await especialidadRepository.UpdateAsync(especialidad);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            return await especialidadRepository.DeleteAsync(id);
        }

    }
}