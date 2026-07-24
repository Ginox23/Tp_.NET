using Domain.Model;

namespace Data
{
    public class EspecialidadRepository : IEspecialidadRepository
    {
        private static readonly List<Especialidad> Especialidades = new List<Especialidad>
        {
            new Especialidad(1, "Clinico"),
            new Especialidad(2, "Cardiologia"),
            new Especialidad(3, "Pediatria"),
            new Especialidad(4, "Traumatologia"),
            new Especialidad(5, "Neurologia")
        };

        public Task<IEnumerable<Especialidad>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Especialidad>>
                (Especialidades.OrderBy(e => e.NombreEspecialidad).ToList());
        }

        public Task<Especialidad?> GetAsync(int id)
        {
            return Task.FromResult(
                Especialidades.FirstOrDefault(e => e.IdEspecialidad == id));
        }

        public Task AddAsync(Especialidad especialidad)
        {
            Especialidades.Add(especialidad);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(Especialidad especialidad)
        {
            var existente = Especialidades.FirstOrDefault(e => e.IdEspecialidad == especialidad.IdEspecialidad);

            if (existente != null)
            {
                existente.SetNombreEspecialidad(especialidad.NombreEspecialidad);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var especialidad = Especialidades.FirstOrDefault(e => e.IdEspecialidad == id);

            if (especialidad != null)
            {
                Especialidades.Remove(especialidad);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        // Método interno sincrónico para uso desde Repository
        internal IEnumerable<Especialidad> GetAllSync()
        {
            return Especialidades.OrderBy(e => e.NombreEspecialidad).ToList();
        }
    }
}