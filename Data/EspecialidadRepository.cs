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
            return Task.FromResult<IEnumerable<Especialidad>>(Especialidades.OrderBy(p => p.NombreEspecialidad).ToList());
        }

        // Método interno sincrónico para uso desde Repository
        internal IEnumerable<Especialidad> GetAllSync()
        {
            return Especialidades.OrderBy(p => p.NombreEspecialidad).ToList();
        }
    }
}
