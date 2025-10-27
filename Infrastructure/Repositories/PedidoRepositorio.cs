using Aplication.DTOs;
using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PedidoRepositorio : IPedido
    {
        private readonly AppDBContext _context;
        public PedidoRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> ObtenerTodosLosPedidos()
        {
            return await _context.Pedidos
                .Include(p => p.detalles_pedido)
                    .ThenInclude(d => d.producto)
                        .ThenInclude(prod => prod.categoria)
                .Include(p => p.usuario)
                .Include(p => p.metodoPago)
                .ToListAsync();
        }

        public async Task<Pedido?> ObtenerPedidoPorId(Guid id)
        {
            return await _context.Pedidos
                .Include(p => p.detalles_pedido)
                    .ThenInclude(d => d.producto)
                        .ThenInclude(prod => prod.categoria)
                .Include(p => p.usuario)
                .Include(p => p.metodoPago)
                .FirstOrDefaultAsync(p => p.id == id);

        }

        public async Task CrearPedido(Pedido pedido)
        {
            // Aseguramos ids y relaciones antes de añadir al contexto
            if (pedido.id == Guid.Empty)
                pedido.id = Guid.NewGuid();

            pedido.estado = "Pendiente";
            pedido.fecha_pedido = DateTime.Now;

            if (pedido.detalles_pedido != null)
            {
                foreach (var detalle in pedido.detalles_pedido)
                {
                    if (detalle.id == Guid.Empty)
                        detalle.id = Guid.NewGuid();

                    // asignar FK explícitamente para evitar ambigüedades
                    detalle.id_pedido = pedido.id;
                }
            }

            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }
        public async Task ActualizarPedido(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }
    }
}