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
            return await context.Pacientes.AsNoTracking().OrderBy(a => a.Apellido).ToListAsync();
        }

        public async Task<Paciente?> GetAsync(int idPaciente)
        {
            return await context.Pacientes.FirstOrDefaultAsync(p => p.IdUsuario == idPaciente);
        }

        public async Task AddAsync(Paciente paciente)
        {
            context.Pacientes.Add(paciente);
            await context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Paciente paciente)
        {
            var existente = await context.Pacientes.FirstOrDefaultAsync(p => p.IdUsuario == paciente.IdUsuario);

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
            var existente = await context.Pacientes.FirstOrDefaultAsync(p => p.IdUsuario == idPaciente);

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
            var query = context.Pacientes.Where(p => p.EmailPaciente.ToLower() == email.ToLower());

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.IdUsuario != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        // Verifica si ya existe un paciente con el DNI indicado.
        public async Task<bool> DniExistsAsync(string dni, int? excludeId = null)
        {
            var query = context.Pacientes.Where(p => p.DniPaciente == dni);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.IdUsuario != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Paciente>> GetByCriteriaAsync(PacienteCriteria criteria)
        {
            string texto = criteria.Texto.ToLower();

            return await context.Pacientes.AsNoTracking().Where(p =>
                    p.Nombre.ToLower().Contains(texto) ||
                    p.Apellido.ToLower().Contains(texto) ||
                    p.EmailPaciente.ToLower().Contains(texto) ||
                    p.DniPaciente.ToLower().Contains(texto))
                .OrderBy(p => p.Apellido)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }
    }
}
