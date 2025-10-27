using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.UseCases
{
    public class ActualizarProducto
    {
        private readonly IProducto _productoRepository;

        public ActualizarProducto(IProducto productoRepository)
        {
            _productoRepository = productoRepository;
        }
        public void ValidarProducto(Producto producto)
        {
            if (producto == null)
            {
                throw new ArgumentNullException(nameof(producto), "El producto no puede ser nulo.");
            }
            if (string.IsNullOrWhiteSpace(producto.nombre) || producto.nombre.Length < 2)
            {
                throw new ArgumentException("El nombre del producto es obligatorio y debe tener al menos 2 caracteres.");
            }
            if (producto.nombre.Length > 100)
            {
                throw new ArgumentException("El nombre del producto no puede exceder los 100 caracteres.");
            }
            if (producto.precio_unitario < 0)
            {
                throw new ArgumentException("El precio unitario no puede ser negativo.");
            }
            if (producto.stock < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }
        }
        public async Task ejecutarAsync(Producto producto,Guid id)
        {
            var productoExistente = await _productoRepository.ObtenerProductoPorId(id);
            if (productoExistente == null)
            {
                throw new ArgumentException("El producto no existe.");
            }
            productoExistente.nombre = producto.nombre;
            productoExistente.descripcion = producto.descripcion;
            productoExistente.precio_unitario = producto.precio_unitario;
            productoExistente.stock = producto.stock;
            productoExistente.estado = producto.estado;
            productoExistente.imagen_url = producto.imagen_url;
            productoExistente.id_categoria = producto.id_categoria;
            await _productoRepository.ActualizarProducto(productoExistente);
        }
    }
}
