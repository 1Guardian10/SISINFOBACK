using Domain.Entity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class ProductoDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public decimal? precio_unitario { get; set; }
        public string? imagen_url { get; set; }
        public int? stock { get; set; }
        public string? estado { get; set; }
    }
    public class ProductoCreacionDTO
    {
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public decimal? precio_unitario { get; set; }
        public int? stock { get; set; }
        public Guid? id_categoria { get; set; }
    }
    public class ProductoConCategoriaDTO : ProductoDTO
    {
        public CategoriaDTO? Categoria { get; set; }
    }
    public class ProductoConImagenDTO
    {
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public decimal? precio_unitario { get; set; }
        public int? stock { get; set; }
        public Guid? id_categoria { get; set; }
        public IFormFile? ImagenArchivo { get; set; }
    }
    public class ProductoActualizarDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public decimal? precio_unitario { get; set; }
        public string? imagen_url { get; set; }
        public int? stock { get; set; }
        public string? estado { get; set; }
        public IFormFile? ImagenArchivo { get; set; }
    }
}
