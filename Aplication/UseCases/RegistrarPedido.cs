using Aplication.DTOs;
using Domain.Entity;
using Domain.Interfaces;

namespace Aplication.UseCases
{
    public class RegistrarPedido
    {
        private readonly IDetallePedido _detallePedidoRepository;
        private readonly IPedido _pedidoRepository;
        private readonly IProducto _productoRepository;

        public RegistrarPedido(IDetallePedido detallePedidoRepository, IPedido pedidoRepository, IProducto productoRepository)
        {
            _detallePedidoRepository = detallePedidoRepository;
            _pedidoRepository = pedidoRepository;
            _productoRepository = productoRepository;
        }

        public async Task<Pedido> EjecutarAsync(CrearPedidoDTO pedidoDto, IEnumerable<CrearDetalleDTO> detallesDto)
        {
            if (pedidoDto == null) throw new ArgumentNullException(nameof(pedidoDto));
            if (detallesDto == null) throw new ArgumentNullException(nameof(detallesDto));

            var pedido = new Pedido
            {
                id = Guid.NewGuid(),
                fecha_pedido = DateTime.UtcNow,
                total = 0m,
                estado = "Pendiente",
                id_usuario = pedidoDto.id_usuario,
                id_metodo_pago = pedidoDto.id_metodo_pago,
                detalles_pedido = new List<DetallePedido>()
            };

            decimal total = 0m;

            foreach (var detalleDto in detallesDto)
            {
                var producto = await _productoRepository.ObtenerProductoPorId(detalleDto.id_producto);
                if (producto == null)
                    throw new InvalidOperationException($"Producto no encontrado: {detalleDto.id_producto}");

                var stockActual = producto.stock ?? 0;
                if (stockActual < detalleDto.cantidad)
                    throw new InvalidOperationException($"Stock insuficiente para '{producto.nombre}'. Stock actual: {stockActual}, solicitado: {detalleDto.cantidad}");

                var precioUnitario = producto.precio_unitario ?? 0m;
                var subtotal = precioUnitario * detalleDto.cantidad;

                // reducir stock en entidad
                producto.stock = stockActual - detalleDto.cantidad;
                await _productoRepository.ActualizarProducto(producto);

                var detalle = new DetallePedido
                {
                    id = Guid.NewGuid(),
                    cantidad = detalleDto.cantidad,
                    subtotal = subtotal,
                    id_producto = producto.id,
                    id_pedido = pedido.id 
                };

                pedido.detalles_pedido.Add(detalle);
                total += subtotal;
            }

            pedido.total = total;

            // Persistir pedido con todos sus detalles en una sola llamada al repositorio
            await _pedidoRepository.CrearPedido(pedido);

            return pedido;
        }
    }
}