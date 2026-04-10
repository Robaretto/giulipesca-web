using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giulipesca.Web.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        public int OdontologoId { get; set; }

        [Required]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Importe { get; set; }

        public Odontologo? Odontologo { get; set; }
    }
}