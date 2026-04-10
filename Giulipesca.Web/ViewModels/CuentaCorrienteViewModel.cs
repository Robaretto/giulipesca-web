namespace Giulipesca.Web.ViewModels
{
    public class CuentaCorrienteViewModel
    {
        public int OdontologoId { get; set; }
        public string OdontologoNombre { get; set; } = string.Empty;

        public decimal TotalPedidos { get; set; }
        public decimal TotalPagos { get; set; }
        public decimal Saldo { get; set; }
    }
}