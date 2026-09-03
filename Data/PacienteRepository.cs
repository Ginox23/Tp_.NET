using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class PacienteRepository : IPacienteRepository
    {
        public readonly TurnosMedicosContext context;

        public PacienteRepository(TurnosMedicosContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Paciente>> GetAllAsync()
        {
            return await context.Pacientes.OrderBy(a => a.ApellidoPaciente).ToListAsync();
        }

        public async Task<Paciente?> GetAsync(int idPaciente)
        {
            return await context.Pacientes.FirstOrDefaultAsync(p => p.IdPaciente == idPaciente);
        }

        public async Task AddAsync(Paciente paciente)
        {
            context.Pacientes.Add(paciente);
            await context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Paciente paciente)
        {
            var existente = await context.Pacientes.FirstOrDefaultAsync(p => p.IdPaciente == paciente.IdPaciente);

            if (existente != null)
            {
                existente.SetNombrePaciente(paciente.NombrePaciente);
                existente.SetApellidoPaciente(paciente.ApellidoPaciente);
                existente.SetDireccionPaciente(paciente.DireccionPaciente);
                existente.SetTelefonoPaciente(paciente.TelefonoPaciente);
                existente.SetEmailPaciente(paciente.EmailPaciente);
                existente.SetDniPaciente(paciente.DniPaciente);
                existente.SetFechaNacPaciente(paciente.FechaNacPaciente);

                await context.SaveChangesAsync();

                return true;
            }

            return false;
        }

        public async Task<bool> DeleteAsync(int idPaciente)
        {
            var existente = await context.Pacientes.FirstOrDefaultAsync(p => p.IdPaciente == idPaciente);

            if (existente != null)
            {
                context.Pacientes.Remove(existente);
                await context.SaveChangesAsync();
                return true;
            }
            return false;

        }

        // Verifica si ya existe un paciente con el email indicado.
        // excludeId se utiliza cuando estamos actualizando un paciente, para no considerar como "duplicado" al mismo paciente que estamos modificando.
        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            // HAcemos una consulta sobre la tabla Pacientes.
            // Comparamos los emails en minúsculas para que la búsqueda no dependa de mayúsculas/minúsculas.
            var query = context.Pacientes.Where(p => p.EmailPaciente.ToLower() == email.ToLower());

            // Si recibimos un ID para excluir, significa que estamos haciendo un Update.
            // Por ejemplo, si estamos modificando al paciente con ID 3, no queremos que su propio email sea considerado duplicado.
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.IdPaciente != excludeId.Value); // uso el where xq quiero saber si existe al menos 1
            }

            // AnyAsync() devuelve true si existe al menos un paciente que cumpla con las condiciones de la consulta.
            return await query.AnyAsync();
        }


        // Verifica si ya existe un paciente con el DNI indicado.
        // Funciona de manera similar a EmailExistsAsync.
        public async Task<bool> DniExistsAsync(string dni, int? excludeId = null)
        {
            // Buscamos pacientes cuyo DNI coincida con el DNI recibido.
            var query = context.Pacientes.Where(p => p.DniPaciente == dni);

            // Si estamos actualizando un paciente, excluimos su propio ID
            // para no detectar su DNI actual como un duplicado.
            if (excludeId.HasValue)
            {
                query = query.Where(p => p.IdPaciente != excludeId.Value);
            }

            // Comprobamos si existe al menos un paciente que cumpla la condición.
            return await query.AnyAsync();
        }
        // Busca pacientes utilizando un texto de búsqueda.
        // El criterio de búsqueda puede utilizarse para encontrar pacientes
        // por diferentes atributos.
        public async Task<IEnumerable<Paciente>> GetByCriteriaAsync(PacienteCriteria criteria)
        {
            // Convertimos el texto de búsqueda a minúsculas
            // para hacer una búsqueda sin distinguir mayúsculas de minúsculas.
            string texto = criteria.Texto.ToLower();

            // Consultamos la tabla Pacientes.
            return await context.Pacientes

                // Buscamos el texto dentro de:
                // - Nombre - Apellido - Email - DNI
                .Where(p =>
                    p.NombrePaciente.ToLower().Contains(texto) ||
                    p.ApellidoPaciente.ToLower().Contains(texto) ||
                    p.EmailPaciente.ToLower().Contains(texto) ||
                    p.DniPaciente.ToLower().Contains(texto))

                // Ordenamos primero por apellido y despues Por Nombre, y Ejecutamos la consulta en SQL Server y obtenemos la lista de pacientes.
                .OrderBy(p => p.ApellidoPaciente).ThenBy(p => p.NombrePaciente).ToListAsync();
        }

    }
}
