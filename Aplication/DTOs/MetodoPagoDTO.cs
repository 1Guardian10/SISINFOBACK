using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.DTOs
{
    public class MetodoPagoDTO
    {
        public Guid id { get; set; }
        public string? nombre { get; set; }
        public string? estado { get; set; }
    }
    public class MetodoPagoCrearDTO
    {
        public string? nombre { get; set; }
    }
}
