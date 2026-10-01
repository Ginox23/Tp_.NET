using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Domain.Model
{
    public class DetalleAtencion
    {
        public int IdDetalleAtencion { get; private set; }

        public int IdAtencion { get; private set; }
        public Atencion Atencion { get; private set; } = null!;
        // esto representa: DetalleAtencion N ─────── 1 Atencion
        public string Descripcion { get; private set; } = string.Empty;

        public int Cantidad { get; private set; }

        public decimal PrecioUnitario { get; private set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;

        private DetalleAtencion()
        {
        }

        public DetalleAtencion(
            int idDetalleAtencion,
            int idAtencion,
            Atencion atencion,
            string descripcion,
            int cantidad,
            decimal precioUnitario)
        {
            SetIdDetalleAtencion(idDetalleAtencion);
            SetIdAtencion(idAtencion);
            SetAtencion(atencion);
            SetDescripcion(descripcion);
            SetCantidad(cantidad);
            SetPrecioUnitario(precioUnitario);
        }

        public void SetIdDetalleAtencion(int id)
        {
            if (id < 0)
                throw new ArgumentException(
                    "El id debe ser mayor o igual que 0",
                    nameof(id));

            IdDetalleAtencion = id;
        }

        public void SetIdAtencion(int idAtencion)
        {
            if (idAtencion <= 0)
                throw new ArgumentException(
                    "El id de atención debe ser mayor que 0",
                    nameof(idAtencion));

            IdAtencion = idAtencion;
        }

        public void SetAtencion(Atencion atencion)
        {
            if (atencion == null)
                throw new ArgumentException(
                    "La atención no puede ser nula",
                    nameof(atencion));

            Atencion = atencion;
        }

        public void SetDescripcion(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException(
                    "La descripción no puede ser nula o vacía",
                    nameof(descripcion));

            Descripcion = descripcion;
        }

        public void SetCantidad(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException(
                    "La cantidad debe ser mayor que 0",
                    nameof(cantidad));

            Cantidad = cantidad;
        }

        public void SetPrecioUnitario(decimal precioUnitario)
        {
            if (precioUnitario < 0)
                throw new ArgumentException(
                    "El precio unitario no puede ser negativo",
                    nameof(precioUnitario));

            PrecioUnitario = precioUnitario;
        }
    }
}
