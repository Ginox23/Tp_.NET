using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class EspecialidadRepository : IEspecialidadRepository
    {
        public readonly TurnosMedicosContext context;

        public EspecialidadRepository(TurnosMedicosContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Especialidad>> GetAllAsync()
        {
            return await context.Especialidades.OrderBy(e => e.IdEspecialidad).ToListAsync();
        }

        public async Task<Especialidad?> GetAsync(int id)
        {
            return await context.Especialidades.FirstOrDefaultAsync(e => e.IdEspecialidad == id);
        }

        public async Task AddAsync(Especialidad especialidad)
        {
            var maxId = await context.Especialidades.MaxAsync(e => (int?)e.IdEspecialidad) ?? 0;
            await context.Database.ExecuteSqlRawAsync($"DBCC CHECKIDENT ('Especialidades', RESEED, {maxId})");

            context.Especialidades.Add(especialidad);
            await context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Especialidad especialidad)
        {
            var existente = await context.Especialidades.FirstOrDefaultAsync(e => e.IdEspecialidad == especialidad.IdEspecialidad);

            if (existente != null)
            {
                existente.SetNombreEspecialidad(especialidad.NombreEspecialidad);
                existente.SetDescription(especialidad.Description);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var especialidad = await context.Especialidades.FirstOrDefaultAsync(e => e.IdEspecialidad == id);

            if (especialidad != null)
            {
                context.Especialidades.Remove(especialidad);
                await context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}