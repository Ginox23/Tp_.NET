using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data;
using Domain.Model;

namespace Application.Services
{
    public class DetalleAtencionService : IDetalleAtencionService
    {
        private readonly IDetalleAtencionRepository detalleRepository;
        private readonly IAtencionRepository atencionRepository;

        public DetalleAtencionService(
            IDetalleAtencionRepository detalleRepository,
            IAtencionRepository atencionRepository)
        {
            this.detalleRepository = detalleRepository;
            this.atencionRepository = atencionRepository;
        }

        public async Task<DetalleAtencion> AddAsync(
            int idAtencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario)
        {
            var atencion = await atencionRepository.GetAsync(idAtencion);

            if (atencion == null)
                throw new ArgumentException(
                    "La atención indicada no existe.");

            var detalle = new DetalleAtencion(
                0,
                idAtencion,
                atencion,
                descripcion,
                cantidad,
                precioUnitario);

            await detalleRepository.AddAsync(detalle);

            return detalle;
        }

        public async Task<DetalleAtencion?> GetAsync(
            int idDetalleAtencion)
        {
            return await detalleRepository.GetAsync(idDetalleAtencion);
        }

        public async Task<IEnumerable<DetalleAtencion>> GetByAtencionAsync(
            int idAtencion)
        {
            var atencion = await atencionRepository.GetAsync(idAtencion);

            if (atencion == null)
                throw new ArgumentException(
                    "La atención indicada no existe.");

            return await detalleRepository.GetByAtencionAsync(idAtencion);
        }

        public async Task UpdateAsync(
            int idDetalleAtencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario)
        {
            var detalle = await detalleRepository.GetAsync(
                idDetalleAtencion);

            if (detalle == null)
                throw new ArgumentException(
                    "El detalle indicado no existe.");

            detalle.SetDescripcion(descripcion);
            detalle.SetCantidad(cantidad);
            detalle.SetPrecioUnitario(precioUnitario);

            await detalleRepository.UpdateAsync(detalle);
        }

        public async Task DeleteAsync(int idDetalleAtencion)
        {
            var detalle = await detalleRepository.GetAsync(
                idDetalleAtencion);

            if (detalle == null)
                throw new ArgumentException(
                    "El detalle indicado no existe.");

            await detalleRepository.DeleteAsync(idDetalleAtencion);
        }
    }
}