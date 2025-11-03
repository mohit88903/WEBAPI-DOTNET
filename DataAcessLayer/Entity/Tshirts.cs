using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcessLayer.Entity
{
    [Table("Tshirts", Schema = "dbo")]
    public class Tshirt
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Size { get; set; }

        public decimal? Price { get; set; }

        public string? ImageUrl { get; set; }

        public int? Stock { get; set; }

        public string? Gender { get; set; }
    }
}