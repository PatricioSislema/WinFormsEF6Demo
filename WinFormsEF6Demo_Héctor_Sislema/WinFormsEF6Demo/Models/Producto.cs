using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsEF6Demo.Models
{    
    [Table("PRODUCTO")]
    public class Producto
    {
        [Key]
        [Column("PRO_CODIGO")]
        public int Codigo { get; set; }

        [Column("PRO_DESCRIPCION")]
        [Required, StringLength(150)]
        public string Descripcion { get; set; } = string.Empty;

        [Column("PRO_ESTADO")]
        [StringLength(1)]
        public string Estado { get; set; } = "A"; // A=activo, I=inactivo

        [Column("PRO_PVP")]
        public decimal PVP { get; set; }

        [Column("PRO_IVA")]
        public int IVA { get; set; }
    }
    


}
