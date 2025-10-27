using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ProductoRepositorio:IProducto
    {
        private readonly AppDBContext _context;

        public ProductoRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task CrearProducto(Producto producto)
        {
            producto.estado = "Activo";
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Producto>> ObtenerTodosLosProductos()
        {
            return await _context.Productos
                .Include(p => p.categoria)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerProductoPorId(Guid id)
        {
            
            var producto = await _context.Productos.FindAsync(id);
            return producto;
        }

        public async Task ActualizarProducto(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
    }
}
