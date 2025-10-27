using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearDetalle
    {
        private readonly IDetallePedido _detalleRepositorio;
        public CrearDetalle(IDetallePedido detalleRepositorio)
        {
            _detalleRepositorio = detalleRepositorio;
        }

        public void ValidarDetalle(DetallePedido detalle)
        {
            if (detalle == null)
            {
                throw new ArgumentNullException(nameof(detalle), "El detalle no puede ser nulo.");
            }
            if (detalle.cantidad <= 0)
            {
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
            }
            if (detalle.subtotal < 0)
            {
                throw new ArgumentException("El subtotal no puede ser negativo.");
            }
            if (detalle.id_pedido == Guid.Empty)
            {
                throw new ArgumentException("El ID del pedido es obligatorio.");
            }
            if (detalle.id_producto == Guid.Empty)
            {
                throw new ArgumentException("El ID del producto es obligatorio.");
            }
        }
        public async Task ejecutarAsync(DetallePedido detalle)
        {
            ValidarDetalle(detalle);
            await _detalleRepositorio.CrearDetalle(detalle);
        }
    }
}
