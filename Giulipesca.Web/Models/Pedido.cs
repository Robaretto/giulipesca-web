using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giulipesca.Web.Models
{
    public class Pedido
    {
        public int Id { get; set; }

        [Required]
        public int OdontologoId { get; set; }

        [Required]
        [StringLength(120)]
        public string NombrePaciente { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TipoTrabajo { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descripcion { get; set; }

        [Required]
        public DateTime FechaPedido { get; set; } = DateTime.Now;

        public DateTime? FechaEntrega { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Importe { get; set; }

        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        public Odontologo? Odontologo { get; set; }
    }
}