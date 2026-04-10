using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Giulipesca.Web.Models
{
    public class Odontologo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telefono { get; set; }

        
        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(300)]
        public string? Observaciones { get; set; }

        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}