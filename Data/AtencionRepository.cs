using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class AtencionRepository : IAtencionRepository
    {
        private readonly TurnosMedicosContext context;

        public AtencionRepository(TurnosMedicosContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(Atencion atencion)
        {
            context.Atenciones.Add(atencion);
            await context.SaveChangesAsync();
        }

        public async Task<Atencion?> GetAsync(int idAtencion)
        {
            return await context.Atenciones
                .FirstOrDefaultAsync(a => a.IdAtencion == idAtencion);
        }

        public async Task UpdateAsync(Atencion atencion)
        {
            context.Atenciones.Update(atencion);
            await context.SaveChangesAsync();
        }
        public async Task<bool> ExisteTurnoAsync( int idMedico,DateTime fechaAtencion,string horaAtencion)
        {
            return await context.Atenciones
                .AnyAsync(a =>
                    a.IdMedico == idMedico &&
                    a.FechaAtencion == fechaAtencion &&
                    a.HoraAtencion == horaAtencion &&
                    a.Estado != EstadoAtencion.CANCELADA);
        }
        public async Task<int> ObtenerProximoNroIngresoAsync()
        {
            int ultimoNroIngreso = await context.Atenciones
                .Select(a => (int?)a.NroIngresoAtencion)
                .MaxAsync() ?? 0;

            return ultimoNroIngreso + 1;
        }
    }
}