using Data;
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
    }
}