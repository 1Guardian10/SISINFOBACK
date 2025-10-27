using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Categoria
    {
        [Key]
        public Guid id { get; set; }
        [StringLength(maximumLength: 100, MinimumLength = 2)]
        public string? nombre { get; set; }
    }
}
