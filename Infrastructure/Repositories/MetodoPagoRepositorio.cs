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
    public class MetodoPagoRepositorio:IMetodoPago
    {
        private readonly AppDBContext _context;

        public MetodoPagoRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MetodoPago>> ObtenerTodosLosMedodosPago()
        {
            return await _context.Metodos_Pago.ToListAsync();
        }
        public async Task<MetodoPago?> ObtenerMetodoPorId(Guid id)
        {
            return await _context.Metodos_Pago.FindAsync(id);
        }

        public async Task CrearMetodoPago(MetodoPago metodoPago)
        {
            metodoPago.estado= "Activo";
            await _context.Metodos_Pago.AddAsync(metodoPago);
            await _context.SaveChangesAsync();
        }
    }
}
