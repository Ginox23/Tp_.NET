using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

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
    }
}