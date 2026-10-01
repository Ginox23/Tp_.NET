using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

namespace Data
{
    public interface IDetalleAtencionRepository
    {
        Task AddAsync(DetalleAtencion detalle);

        Task<DetalleAtencion?> GetAsync(int idDetalleAtencion);

        Task<IEnumerable<DetalleAtencion>> GetByAtencionAsync(
            int idAtencion);

        Task UpdateAsync(DetalleAtencion detalle);

        Task DeleteAsync(int idDetalleAtencion);
    }
}
