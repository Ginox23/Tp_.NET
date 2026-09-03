using DTOs;

namespace Application.Services
{
    public interface IMedicoService
    {
        Task<MedicoDTO> AddAsync(CreateMedicoDTO dto);
        Task<bool> DeleteAsync(string mat);
        Task<MedicoDTO?> GetAsync(string mat);
        Task<IEnumerable<MedicoDTO>> GetAllAsync();
        Task<bool> UpdateAsync(MedicoDTO dto);
        Task<IEnumerable<MedicoDTO>> GetByCriteriaAsync(MedicoCriteriaDTO criteriaDTO);
    }
}