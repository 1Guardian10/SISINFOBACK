using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class CrearCategoria
    {
        private readonly ICategoria _categoriaRepositorio;

        public CrearCategoria(ICategoria categoriaRepositorio)
        {
            _categoriaRepositorio = categoriaRepositorio;
        }

        public async Task ejecutarAsync(Categoria categoria)
        {
            ValidarCategoria(categoria);
            await _categoriaRepositorio.CrearCategoria(categoria);
        }

        private void ValidarCategoria(Categoria categoria)
        {
            if (categoria == null)
            {
                throw new ArgumentNullException(nameof(categoria), "La categoría no puede ser nula.");
            }

            if (string.IsNullOrWhiteSpace(categoria.nombre) || categoria.nombre.Length < 2)
            {
                throw new ArgumentException("El nombre de la categoría es obligatorio y debe tener al menos 2 caracteres.");
            }

            if (categoria.nombre.Length > 100)
            {
                throw new ArgumentException("El nombre de la categoría no puede exceder los 100 caracteres.");
            }
        }
    }
}
