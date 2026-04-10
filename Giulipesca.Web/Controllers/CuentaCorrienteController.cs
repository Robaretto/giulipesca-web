using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Giulipesca.Web.Data;
using Giulipesca.Web.ViewModels;

namespace Giulipesca.Web.Controllers
{
    public class CuentaCorrienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CuentaCorrienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var odontologos = await _context.Odontologos
                .Include(o => o.Pedidos)
                .Include(o => o.Pagos)
                .ToListAsync();

            var lista = odontologos.Select(o => new CuentaCorrienteViewModel
            {
                OdontologoId = o.Id,
                OdontologoNombre = o.Nombre,
                TotalPedidos = o.Pedidos.Sum(p => p.Importe),
                TotalPagos = o.Pagos.Sum(p => p.Importe),
                Saldo = o.Pedidos.Sum(p => p.Importe) - o.Pagos.Sum(p => p.Importe)
            }).ToList();

            return View(lista);
        }
    }
}