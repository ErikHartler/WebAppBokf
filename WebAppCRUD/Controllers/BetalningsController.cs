using System.Linq;
using System.Threading.Tasks;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAppCRUD.Controllers
{
    public class BetalningsController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            var payments = _context.Betalning
                .AsNoTracking()
                .Include(payment => payment.BetalsattNavigation)
                .Include(payment => payment.KundnrNavigation)
                .Include(payment => payment.KundfakturanrNavigation)
                .Include(payment => payment.LeverantorsnrNavigation)
                .Include(payment => payment.LevfakturanrNavigation)
                .OrderByDescending(payment => payment.Transdatum)
                .ThenByDescending(payment => payment.Id);
            return View(await payments.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var payment = await GetPaymentWithRelations()
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            return payment == null ? NotFound() : View(payment);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateOptions();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Transdatum,Betalsatt,Gironr,Inbetalning,Utbetalning,Kundnr,Kundfakturanr,Leverantorsnr,Levfakturanr,Registreringsdatum,RegistreradAv")] Betalning payment)
        {
            await ValidateReferences(payment);
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateOptions(payment);
            return View(payment);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var payment = await _context.Betalning.FindAsync(id.Value);
            if (payment == null)
            {
                return NotFound();
            }

            await PopulateOptions(payment);
            return View(payment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Transdatum,Betalsatt,Gironr,Inbetalning,Utbetalning,Kundnr,Kundfakturanr,Leverantorsnr,Levfakturanr,Registreringsdatum,RegistreradAv")] Betalning payment)
        {
            if (id != payment.Id)
            {
                return NotFound();
            }

            var existingPayment = await _context.Betalning.FindAsync(id);
            if (existingPayment == null)
            {
                return NotFound();
            }

            await ValidateReferences(payment);
            if (!ModelState.IsValid)
            {
                await PopulateOptions(payment);
                return View(payment);
            }

            _context.Entry(existingPayment).CurrentValues.SetValues(payment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var payment = await GetPaymentWithRelations()
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            return payment == null ? NotFound() : View(payment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Betalning.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            _context.Betalning.Remove(payment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private IQueryable<Betalning> GetPaymentWithRelations()
        {
            return _context.Betalning
                .Include(payment => payment.BetalsattNavigation)
                .Include(payment => payment.KundnrNavigation)
                .Include(payment => payment.KundfakturanrNavigation)
                .Include(payment => payment.LeverantorsnrNavigation)
                .Include(payment => payment.LevfakturanrNavigation);
        }

        private async Task ValidateReferences(Betalning payment)
        {
            if (string.IsNullOrWhiteSpace(payment.Betalsatt) ||
                !await _context.Betalsatt.AnyAsync(item => item.Kod == payment.Betalsatt))
            {
                ModelState.AddModelError(nameof(payment.Betalsatt), "Välj ett giltigt betalningssätt.");
            }

            if (!await _context.Kund.AnyAsync(item => item.Kundnummer == payment.Kundnr))
            {
                ModelState.AddModelError(nameof(payment.Kundnr), "Välj en giltig kund.");
            }

            if (payment.Kundfakturanr.HasValue &&
                !await _context.Faktura.AnyAsync(item => item.Fakturanummer == payment.Kundfakturanr.Value))
            {
                ModelState.AddModelError(nameof(payment.Kundfakturanr), "Välj en giltig kundfaktura.");
            }

            if (payment.Leverantorsnr.HasValue &&
                !await _context.Leverantor.AnyAsync(item => item.Leverantorsnummer == payment.Leverantorsnr.Value))
            {
                ModelState.AddModelError(nameof(payment.Leverantorsnr), "Välj en giltig leverantör.");
            }

            if (payment.Levfakturanr.HasValue &&
                !await _context.LevFaktura.AnyAsync(item => item.LevFakturanummer == payment.Levfakturanr.Value))
            {
                ModelState.AddModelError(nameof(payment.Levfakturanr), "Välj en giltig leverantörsfaktura.");
            }
        }

        private async Task PopulateOptions(Betalning payment = null)
        {
            ViewData[nameof(Betalning.Betalsatt)] = new SelectList(
                await _context.Betalsatt.AsNoTracking().OrderBy(item => item.Kod).ToListAsync(),
                nameof(Betalsatt.Kod), nameof(Betalsatt.Beskrivning), payment?.Betalsatt);
            ViewData[nameof(Betalning.Kundnr)] = new SelectList(
                await _context.Kund.AsNoTracking().OrderBy(item => item.Kundnummer).ToListAsync(),
                nameof(Kund.Kundnummer), nameof(Kund.Kundnummer), payment?.Kundnr);
            ViewData[nameof(Betalning.Kundfakturanr)] = new SelectList(
                await _context.Faktura.AsNoTracking().OrderBy(item => item.Fakturanummer).ToListAsync(),
                nameof(Faktura.Fakturanummer), nameof(Faktura.Fakturanummer), payment?.Kundfakturanr);
            ViewData[nameof(Betalning.Leverantorsnr)] = new SelectList(
                await _context.Leverantor.AsNoTracking().OrderBy(item => item.Leverantorsnummer).ToListAsync(),
                nameof(Leverantor.Leverantorsnummer), nameof(Leverantor.Leverantorsnummer), payment?.Leverantorsnr);
            ViewData[nameof(Betalning.Levfakturanr)] = new SelectList(
                await _context.LevFaktura.AsNoTracking().OrderBy(item => item.LevFakturanummer).ToListAsync(),
                nameof(LevFaktura.LevFakturanummer), nameof(LevFaktura.LevFakturanummer), payment?.Levfakturanr);
        }
    }
}
