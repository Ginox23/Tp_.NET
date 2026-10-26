using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class MedicoRepository : IMedicoRepository
    {
        public readonly TurnosMedicosContext context;

        public MedicoRepository(TurnosMedicosContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(Medico medico)
        {
            context.Medicos.Add(medico);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(string nroMatricula)
        {
            var medico = await context.Medicos.FirstOrDefaultAsync(m => m.NroMatricula == nroMatricula);
            if (medico != null)
            {
                context.Medicos.Remove(medico);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Medico?> GetAsync(string nroMatricula)
        {
            return await context.Medicos.Include(m => m.Especialidad).FirstOrDefaultAsync(m => m.NroMatricula == nroMatricula);
        }

        public async Task<IEnumerable<Medico>> GetAllAsync()
        {
            return await context.Medicos.AsNoTracking().Include(m => m.Especialidad).OrderBy(m => m.Apellido).ToListAsync();
        }

        public async Task<bool> UpdateAsync(Medico medico)
        {
            var existing = await context.Medicos.FirstOrDefaultAsync(m => m.NroMatricula == medico.NroMatricula);
            if (existing != null)
            {
                existing.SetNombreMedico(medico.NombreMedico);
                existing.SetApellidoMedico(medico.ApellidoMedico);
                existing.SetTelefonoMedico(medico.TelefonoMedico);
                existing.SetIdEspecialidad(medico.IdEspecialidad);
                if (medico.Especialidad != null)
                {
                    existing.SetEspecialidad(medico.Especialidad);
                }

                await context.SaveChangesAsync();
                return true; 
            }
            return false;
        }

        public async Task<bool> MatExistsAsync(string nroMatricula, string? excludeMatricula = null)
        {
            var query = context.Medicos.Where(m => m.NroMatricula.ToLower() == nroMatricula.ToLower());
            if (!string.IsNullOrWhiteSpace(excludeMatricula))
            {
                query = query.Where(m => m.NroMatricula != excludeMatricula);
            }
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Medico>> GetByCriteriaAsync(MedicoCriteria criteria)
        {
            string searchTerm = criteria.Texto.ToLower();

            return await context.Medicos.AsNoTracking().Include(m => m.Especialidad).Where(m =>
                m.Nombre.ToLower().Contains(searchTerm) ||
                m.Apellido.ToLower().Contains(searchTerm) ||
                m.NroMatricula.ToLower().Contains(searchTerm) ||
                (m.Especialidad != null && m.Especialidad.NombreEspecialidad.ToLower().Contains(searchTerm))
            ).OrderBy(m => m.Apellido).ThenBy(m => m.Nombre).ToListAsync();
        }
    }
}
