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
    public class CategoriaRepositorio:ICategoria
    {

        private readonly AppDBContext _context;

        public CategoriaRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> ObtenerTodosLasCategorias()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> ObtenerCategoriaPorId(Guid id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task CrearCategoria(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }
    }
}
