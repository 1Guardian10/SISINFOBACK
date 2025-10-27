using Domain.Interfaces;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class DetalleRepositorio:IDetallePedido
    {
        private readonly AppDBContext _context;
        public DetalleRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task CrearDetalle(DetallePedido detalle)
        {
            await _context.Detalles_Pedidos.AddAsync(detalle);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<DetallePedido>> ObtenerTodosLosDetallesPedido()
        {
            return await _context.Detalles_Pedidos.ToListAsync();
        }

        public async Task<DetallePedido?> ObtenerDetallePorId(Guid id)
        {
            return await _context.Detalles_Pedidos.FindAsync(id);
        }
    }
}
