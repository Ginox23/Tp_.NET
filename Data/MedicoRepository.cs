using Domain.Model;

namespace Data
{
    public class MedicoRepository : IMedicoRepository
    {
        private static readonly List<Medico> medicos = new List<Medico>();

        public Task AddAsync(Medico medico)
        {
            medicos.Add(medico);
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(string nroMatricula)
        {
            var medico = medicos.FirstOrDefault(m => m.NroMatricula == nroMatricula);
            if (medico != null)
            {
                medicos.Remove(medico);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<Medico?> GetAsync(string nroMatricula)
        {
            return Task.FromResult(medicos.FirstOrDefault(m => m.NroMatricula == nroMatricula));
        }

        public Task<IEnumerable<Medico>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Medico>>(medicos.ToList());
        }

        public Task<bool> UpdateAsync(Medico medico)
        {
            var existing = medicos.FirstOrDefault(m => m.NroMatricula == medico.NroMatricula);
            if (existing != null)
            {
                existing.SetNombreMedico(medico.NombreMedico);
                existing.SetApellidoMedico(medico.ApellidoMedico);
                existing.SetTelefonoMedico(medico.TelefonoMedico);
                existing.SetEspecialidad(medico.Especialidad);

                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> MatExistsAsync(string nroMatricula, string? excludeMatricula = null)
        {
            var query = medicos.Where(m => m.NroMatricula.ToLower() == nroMatricula.ToLower());
            if (!string.IsNullOrWhiteSpace(excludeMatricula))
            {
                query = query.Where(m => m.NroMatricula != excludeMatricula);
            }
            return Task.FromResult(query.Any());
        }

        public Task<IEnumerable<Medico>> GetByCriteriaAsync(MedicoCriteria criteria)
        {
            string searchTerm = criteria.Texto.ToLower();

            IEnumerable<Medico> result = medicos.Where(m =>
                m.NombreMedico.ToLower().Contains(searchTerm) ||
                m.ApellidoMedico.ToLower().Contains(searchTerm) ||
                m.NroMatricula.ToLower().Contains(searchTerm) ||
                m.Especialidad.NombreEspecialidad.ToLower().Contains(searchTerm)
            ).OrderBy(m => m.ApellidoMedico).ThenBy(m => m.NombreMedico).ToList();

            return Task.FromResult(result);
        }
    }
}