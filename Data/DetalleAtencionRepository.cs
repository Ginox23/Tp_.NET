using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class DetalleAtencionRepository : IDetalleAtencionRepository
    {
        private readonly TurnosMedicosContext context;

        public DetalleAtencionRepository(TurnosMedicosContext context)
        {
            this.context = context;
        }

        public async Task AddAsync(DetalleAtencion detalle)
        {
            context.Set<DetalleAtencion>().Add(detalle);
            await context.SaveChangesAsync();
        }

        public async Task<DetalleAtencion?> GetAsync(int idDetalleAtencion)
        {
            return await context.Set<DetalleAtencion>()
                .Include(d => d.Atencion)
                .FirstOrDefaultAsync(
                    d => d.IdDetalleAtencion == idDetalleAtencion);
        }

        public async Task<IEnumerable<DetalleAtencion>> GetByAtencionAsync(
            int idAtencion)
        {
            return await context.Set<DetalleAtencion>()
                .Where(d => d.IdAtencion == idAtencion)
                .ToListAsync();
        }

        public async Task UpdateAsync(DetalleAtencion detalle)
        {
            context.Set<DetalleAtencion>().Update(detalle);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int idDetalleAtencion)
        {
            var detalle = await context.Set<DetalleAtencion>()
                .FirstOrDefaultAsync(
                    d => d.IdDetalleAtencion == idDetalleAtencion);

            if (detalle != null)
            {
                context.Set<DetalleAtencion>().Remove(detalle);
                await context.SaveChangesAsync();
            }
        }
    }
}
