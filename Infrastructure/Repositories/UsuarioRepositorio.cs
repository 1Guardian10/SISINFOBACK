using Domain.Entity;
using Domain.Interfaces;
using Infrastructure.DATA;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UsuarioRepositorio:IUsuario
    {
        private readonly AppDBContext _context;

        // Constructor CORREGIDO
        public UsuarioRepositorio(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Usuario>> ObtenerTodosLosUsuarios()
        {
            return await _context.Usuarios
            .Include(u => u.rol)
            .ToListAsync();
        }
        public async Task<Usuario?> ObtenerUsuarioPorId(Guid id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task CrearUsuario(Usuario usuario)
        {
            usuario.fecha_registro=DateTime.Now;
            usuario.estado="Activo";
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }
        public async Task ActualizarUsuario(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
