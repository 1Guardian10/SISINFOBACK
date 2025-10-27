using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearRol
    {
        private readonly IRol _rolRepositorio;

        public CrearRol(IRol rolRepositorio)
        {
            _rolRepositorio = rolRepositorio;
        }

        public async Task ejecutarAsync(Rol rol)
        {
            ValidarRol(rol);
            await _rolRepositorio.CrearRol(rol);
        }
        private void ValidarRol(Rol rol)
        {
            if (rol == null)
            {
                throw new ArgumentNullException(nameof(rol), "El rol no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(rol.nombre) || rol.nombre.Length < 2)
            {
                throw new ArgumentException("El nombre del rol es obligatorio y debe tener al menos 2 caracteres.");
            }

            if (rol.nombre.Length > 100)
            {
                throw new ArgumentException("El nombre del rol no puede exceder los 100 caracteres.");
            }
        }
    }
}
