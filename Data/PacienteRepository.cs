using Domain.Model;

namespace Data
{
    public class PacienteRepository : IPacienteRepository
    {
        private static readonly List<Paciente> pacientes = new List<Paciente>();
        private static int nextId = 1;

        public Task AddAsync(Paciente paciente)
        {
            // Simular auto-increment de ID
            paciente.SetIdPaciente(nextId);
            nextId++;

            /*
                        // Asignar navigation property del País
                        var paisRepo = new PaisRepository();
                        var pais = paisRepo.GetAllSync().FirstOrDefault(p => p.Id == paciente.PaisId);
                        if (pais != null)
                            paciente.SetPais(pais);
            */
            pacientes.Add(paciente);
            return Task.CompletedTask;
        }


        public Task<bool> DeleteAsync(int id)
        {
            var paciente = pacientes.FirstOrDefault(c => c.IdPaciente == id);
            if (paciente != null)
            {
                pacientes.Remove(paciente);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<Paciente?> GetAsync(int id)
        {
            return Task.FromResult(pacientes.FirstOrDefault(c => c.IdPaciente == id));
        }

        public Task<IEnumerable<Paciente>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Paciente>>(pacientes.ToList());
        }

        public Task<bool> UpdateAsync(Paciente paciente)
        {
            var existing = pacientes.FirstOrDefault(c => c.IdPaciente == paciente.IdPaciente);
            if (existing != null)
            {
                existing.SetNombrePaciente(paciente.NombrePaciente);
                existing.SetApellidoPaciente(paciente.ApellidoPaciente);
                existing.SetEmailPaciente(paciente.EmailPaciente);

                /*
                // Actualizar navigation property del País
                var paisRepo = new PaisRepository();
                var pais = paisRepo.GetAllSync().FirstOrDefault(p => p.Id == paciente.PaisId);
                if (pais != null)
                    existing.SetPais(pais);
                */
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var query = pacientes.Where(c => c.EmailPaciente.ToLower() == email.ToLower());
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.IdPaciente != excludeId.Value);
            }
            return Task.FromResult(query.Any());
        }

        public Task<bool> DniExistsAsync(string dni, int? excludeId = null)
        {
            var exists = pacientes.Any(p => p.DniPaciente == dni && (!excludeId.HasValue || p.IdPaciente != excludeId.Value));
            return Task.FromResult(exists);
        }
        public Task<IEnumerable<Paciente>> GetByCriteriaAsync(PacienteCriteria criteria)
        {
            string searchTerm = criteria.Texto.ToLower();

            IEnumerable<Paciente> result = pacientes.Where(c =>
                c.NombrePaciente.ToLower().Contains(searchTerm) ||
                c.ApellidoPaciente.ToLower().Contains(searchTerm) ||
                c.EmailPaciente.ToLower().Contains(searchTerm)
            ).OrderBy(c => c.NombrePaciente).ThenBy(c => c.ApellidoPaciente).ToList();

            return Task.FromResult(result);
        }
    }
}
