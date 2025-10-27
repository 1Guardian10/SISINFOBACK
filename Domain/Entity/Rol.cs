using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Rol
    {
        [Key]
        public Guid id { get; set; }
        [StringLength(maximumLength: 50, MinimumLength = 2)]
        public string? nombre { get; set; }
        [JsonIgnore]
        public ICollection<Usuario>? usuarios { get; set; }
    }
}
