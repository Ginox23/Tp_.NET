using Domain.Model;

namespace Data
{
    public interface IMedicoRepository
    {
        Task AddAsync(Medico medico);
        Task<bool> DeleteAsync(string mat);
        Task<Medico?> GetAsync(string mat);
        Task<IEnumerable<Medico>> GetAllAsync();
        Task<bool> UpdateAsync(Medico medico);
        Task<bool> MatExistsAsync(string mat, string? excludeMat = null);
        Task<IEnumerable<Medico>> GetByCriteriaAsync(MedicoCriteria criteria);
    }
}