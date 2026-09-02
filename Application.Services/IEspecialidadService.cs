using DTOs;

namespace Application.Services
{
    public interface IEspecialidadService
    {
        Task<EspecialidadDTO> AddAsync(CreateEspecialidadDTO dto);

        Task<bool> DeleteAsync(int id);

        Task<EspecialidadDTO?> GetAsync(int id);

        Task<IEnumerable<EspecialidadDTO>> GetAllAsync();

        Task<bool> UpdateAsync(EspecialidadDTO dto);
    }
}