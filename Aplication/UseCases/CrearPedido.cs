using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearPedido
    {
        private readonly IPedido _pedidoRepositorio;
        public CrearPedido(IPedido pedidoRepositorio)
        {
            _pedidoRepositorio = pedidoRepositorio;
        }
        public void ValidarPedido(Pedido pedido)
        {
            if (pedido == null)
            {
                throw new ArgumentNullException(nameof(pedido), "El pedido no puede ser nulo.");
            }
            if (pedido.total <= 0)
            {
                throw new ArgumentException("El total del pedido debe ser mayor que cero.");
            }
            if (pedido.id_usuario == Guid.Empty)
            {
                throw new ArgumentException("El ID del usuario es obligatorio.");
            }
            if (pedido.id_metodo_pago == Guid.Empty)
            {
                throw new ArgumentException("El ID del método de pago es obligatorio.");
            }
        }
        public async Task ejecutarAsync(Pedido pedido)
        {
            ValidarPedido(pedido);
            await _pedidoRepositorio.CrearPedido(pedido);
        }
    }
}
