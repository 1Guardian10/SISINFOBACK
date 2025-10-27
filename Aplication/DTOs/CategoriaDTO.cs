using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class CategoriaDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
    }

    public class CategoriaCrearDTO
    {
        public string? nombre { get; set; }
    }
}
