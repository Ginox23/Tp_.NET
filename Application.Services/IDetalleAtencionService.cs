using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Model;

namespace Application.Services
{
    public interface IDetalleAtencionService
    {
        Task<DetalleAtencion> AddAsync(
            int idAtencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario);

        Task<DetalleAtencion?> GetAsync(int idDetalleAtencion);

        Task<IEnumerable<DetalleAtencion>> GetByAtencionAsync(
            int idAtencion);

        Task UpdateAsync(
            int idDetalleAtencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario);

        Task DeleteAsync(int idDetalleAtencion);
    }
}