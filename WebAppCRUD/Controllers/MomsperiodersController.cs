using System.Linq;
using System.Threading.Tasks;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAppCRUD.Controllers
{
    public class MomsperiodersController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            var periods = _context.Momsperioder
                .Include(period => period.VerifikationsnrNavigation)
                .OrderBy(period => period.MomsperiodStart)
                .ThenBy(period => period.Id);
            return View(await periods.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder
                .Include(item => item.VerifikationsnrNavigation)
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            if (period == null)
            {
                return NotFound();
            }

            return View(period);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateVerifikationOptions();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MomsperiodStart,MomsperiodSlut,SenasteInbetDatum,Verifikationsnr")] Momsperioder period)
        {
            await ValidatePeriod(period);
            if (ModelState.IsValid)
            {
                _context.Add(period);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateVerifikationOptions(period.Verifikationsnr);
            return View(period);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder.FindAsync(id.Value);
            if (period == null)
            {
                return NotFound();
            }

            await PopulateVerifikationOptions(period.Verifikationsnr);
            return View(period);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,MomsperiodStart,MomsperiodSlut,SenasteInbetDatum,Verifikationsnr")] Momsperioder period)
        {
            if (id != period.Id)
            {
                return NotFound();
            }

            var existingPeriod = await _context.Momsperioder.FindAsync(id);
            if (existingPeriod == null)
            {
                return NotFound();
            }

            await ValidatePeriod(period, id);
            if (!ModelState.IsValid)
            {
                await PopulateVerifikationOptions(period.Verifikationsnr);
                return View(period);
            }

            existingPeriod.MomsperiodStart = period.MomsperiodStart;
            existingPeriod.MomsperiodSlut = period.MomsperiodSlut;
            existingPeriod.SenasteInbetDatum = period.SenasteInbetDatum;
            existingPeriod.Verifikationsnr = period.Verifikationsnr;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder
                .Include(item => item.VerifikationsnrNavigation)
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            if (period == null)
            {
                return NotFound();
            }

            return View(period);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var period = await _context.Momsperioder.FindAsync(id);
            if (period == null)
            {
                return NotFound();
            }

            _context.Momsperioder.Remove(period);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidatePeriod(Momsperioder period, int? currentId = null)
        {
            if (await _context.Momsperioder.AnyAsync(item =>
                    item.Id != currentId && item.MomsperiodStart == period.MomsperiodStart))
            {
                ModelState.AddModelError(nameof(period.MomsperiodStart), "Det finns redan en momsperiod med detta startdatum.");
            }

            if (period.Verifikationsnr.HasValue &&
                !await _context.Verifikation.AnyAsync(item => item.Verifikationsnummer == period.Verifikationsnr.Value))
            {
                ModelState.AddModelError(nameof(period.Verifikationsnr), "Välj en giltig verifikation.");
            }
        }

        private async Task PopulateVerifikationOptions(int? selectedVerifikationsnr = null)
        {
            ViewData[nameof(Momsperioder.Verifikationsnr)] = new SelectList(
                await _context.Verifikation.OrderBy(item => item.Verifikationsnummer).ToListAsync(),
                nameof(Verifikation.Verifikationsnummer),
                nameof(Verifikation.Verifikationsnummer),
                selectedVerifikationsnr);
        }
    }
}
