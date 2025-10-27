using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IRol
    {
        Task CrearRol(Rol rol);

        Task<Rol?> ObtenerRolPorId(Guid id);

        Task<IEnumerable<Rol>> ObtenerTodosLosRoles();

        Task<IEnumerable<Rol>> ObtenerRolesConUsuarios();
    }
}
