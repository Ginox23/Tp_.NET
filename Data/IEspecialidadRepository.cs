using Domain.Model;

namespace Data
{
    public interface IEspecialidadRepository
    {
        Task<IEnumerable<Especialidad>> GetAllAsync();

        Task<Especialidad?> GetAsync(int id);

        Task AddAsync(Especialidad especialidad);

        Task<bool> UpdateAsync(Especialidad especialidad);

        Task<bool> DeleteAsync(int id);
    }
}
