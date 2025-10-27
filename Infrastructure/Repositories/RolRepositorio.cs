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
    public class RolRepositorio:IRol
    {
        private readonly AppDBContext _context;

        public RolRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rol>> ObtenerTodosLosRoles()
        {
            return await _context.Roles.ToListAsync();
        }
        public async Task<IEnumerable<Rol>> ObtenerRolesConUsuarios()
        {
            return await _context.Roles
                .Include(r => r.usuarios)
                .ToListAsync();
        }
        public async Task<Rol?> ObtenerRolPorId(Guid id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task CrearRol(Rol rol)
        {
            await _context.Roles.AddAsync(rol);
            await  _context.SaveChangesAsync();
        }
    }
}
