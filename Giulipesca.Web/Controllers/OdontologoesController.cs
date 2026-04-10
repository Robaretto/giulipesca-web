using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Giulipesca.Web.Data;
using Giulipesca.Web.Models;
using Giulipesca.Web.Services;

namespace Giulipesca.Web.Controllers
{
    public class OdontologoesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PdfService _pdfService;

        public OdontologoesController(ApplicationDbContext context, PdfService pdfService)
        {
            _context = context;
            _pdfService = pdfService;
        }

        // GET: Odontologoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Odontologos.ToListAsync());
        }

        // GET: Odontologoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var odontologo = await _context.Odontologos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (odontologo == null)
                return NotFound();

            return View(odontologo);
        }

        // GET: Odontologoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Odontologoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Telefono,Direccion,Observaciones")] Odontologo odontologo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(odontologo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(odontologo);
        }

        // GET: Odontologoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var odontologo = await _context.Odontologos.FindAsync(id);

            if (odontologo == null)
                return NotFound();

            return View(odontologo);
        }

        // POST: Odontologoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono,Direccion,Observaciones")] Odontologo odontologo)
        {
            if (id != odontologo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(odontologo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OdontologoExists(odontologo.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(odontologo);
        }

        // GET: Odontologoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var odontologo = await _context.Odontologos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (odontologo == null)
                return NotFound();

            return View(odontologo);
        }

        // POST: Odontologoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var odontologo = await _context.Odontologos.FindAsync(id);

            if (odontologo != null)
                _context.Odontologos.Remove(odontologo);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ComprobanteDeuda(int id)
        {
            var odontologo = await _context.Odontologos
                .FirstOrDefaultAsync(o => o.Id == id);

            if (odontologo == null)
                return NotFound();

            var pedidos = await _context.Pedidos
                .Where(p => p.OdontologoId == id)
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();

            var pagos = await _context.Pagos
                .Where(p => p.OdontologoId == id)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();

            var pdf = _pdfService.GenerarComprobanteDeuda(odontologo, pedidos, pagos);

            return File(pdf, "application/pdf", $"deuda_{odontologo.Nombre}.pdf");
        }

        private bool OdontologoExists(int id)
        {
            return _context.Odontologos.Any(e => e.Id == id);
        }
    }
}