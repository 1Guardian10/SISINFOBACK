using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class ActualizarPedido
    {
        private readonly IPedido _productoRepository;
        private readonly IMetodoPago _metodoPagoRepository;
        private readonly IUsuario _usuarioRepository;
        public ActualizarPedido(
            IPedido productoRepository, IMetodoPago metodoPagoRepository, 
            IUsuario usuarioRepository)
        {
            _productoRepository = productoRepository;
            _metodoPagoRepository = metodoPagoRepository;
            _usuarioRepository = usuarioRepository;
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
        }

        public async Task ejecutarAsync(Pedido pedido, Guid id)
        {
            var existente = await _productoRepository.ObtenerPedidoPorId(id);
            if (existente == null) throw new ArgumentException("Pedido no existe.");

            // si el request intentara cambiar los FKs, validar su existencia
            if (pedido.id_metodo_pago != Guid.Empty)
            {
                var m = await _metodoPagoRepository.ObtenerMetodoPorId(pedido.id_metodo_pago);
                if (m == null) throw new ArgumentException("Método de pago no existe.");
                existente.id_metodo_pago = pedido.id_metodo_pago;
            }
            if (pedido.id_usuario != Guid.Empty)
            {
                var u = await _usuarioRepository.ObtenerUsuarioPorId(pedido.id_usuario);
                if (u == null) throw new ArgumentException("Usuario no existe.");
                existente.id_usuario = pedido.id_usuario;
            }

            existente.total = pedido.total;
            existente.estado = pedido.estado;

            await _productoRepository.ActualizarPedido(existente);
        }
    }
}