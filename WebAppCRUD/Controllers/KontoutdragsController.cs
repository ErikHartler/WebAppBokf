using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;

namespace WebAppCRUD.Controllers
{
    public class KontoutdragsController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            var kontoutdrag = await _context.Kontoutdrag
                .Include(k => k.KundnummerNavigation)
                .Include(k => k.FrankontonummerNavigation)
                .Include(k => k.LandskodNavigation)
                .Include(k => k.ValutaNavigation)
                .OrderByDescending(k => k.Bokforingsdatum)
                .ThenByDescending(k => k.Id)
                .ToListAsync();
            return View(kontoutdrag);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var kontoutdrag = await _context.Kontoutdrag
                .AsNoTracking()
                .Include(k => k.KundnummerNavigation)
                .Include(k => k.FrankontonummerNavigation)
                .Include(k => k.LandskodNavigation)
                .Include(k => k.ValutaNavigation)
                .FirstOrDefaultAsync(k => k.Id == id.Value);
            if (kontoutdrag == null)
            {
                return NotFound();
            }

            return View(kontoutdrag);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateValutaOptions();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Kundnummer,Frankontonummer,Landskod,Bokforingsdatum,Transaktionsdatum,Valuteringsdatum,Referens,Valuta,Belopp,ValutaKod,TeckenBelopp,UrsprungligValuta,UrsprungligtBelopp,MottagandeKontonummer,EgenReferensId,EgenReferens,Transaktionskod,Transaktionskodtext,Transaktionstext,Handelsetext,Saldo,TeckenSaldo,Bankgironummer")] Kontoutdrag kontoutdrag)
        {
            await ValidateValuta(kontoutdrag);
            if (ModelState.IsValid)
            {
                _context.Add(kontoutdrag);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateValutaOptions(kontoutdrag.ValutaKod);
            return View(kontoutdrag);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var kontoutdrag = await _context.Kontoutdrag.FindAsync(id.Value);
            if (kontoutdrag == null)
            {
                return NotFound();
            }

            await PopulateValutaOptions(kontoutdrag.ValutaKod);
            return View(kontoutdrag);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Kundnummer,Frankontonummer,Landskod,Bokforingsdatum,Transaktionsdatum,Valuteringsdatum,Referens,Valuta,Belopp,ValutaKod,TeckenBelopp,UrsprungligValuta,UrsprungligtBelopp,MottagandeKontonummer,EgenReferensId,EgenReferens,Transaktionskod,Transaktionskodtext,Transaktionstext,Handelsetext,Saldo,TeckenSaldo,Bankgironummer")] Kontoutdrag kontoutdrag)
        {
            if (id != kontoutdrag.Id)
            {
                return NotFound();
            }

            await ValidateValuta(kontoutdrag);
            if (!ModelState.IsValid)
            {
                await PopulateValutaOptions(kontoutdrag.ValutaKod);
                return View(kontoutdrag);
            }

            var existingKontoutdrag = await _context.Kontoutdrag.FindAsync(id);
            if (existingKontoutdrag == null)
            {
                return NotFound();
            }

            string legacyValuta = existingKontoutdrag.Valuta;
            _context.Entry(existingKontoutdrag).CurrentValues.SetValues(kontoutdrag);
            existingKontoutdrag.Valuta = legacyValuta;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var kontoutdrag = await _context.Kontoutdrag
                .Include(k => k.KundnummerNavigation)
                .Include(k => k.FrankontonummerNavigation)
                .Include(k => k.LandskodNavigation)
                .Include(k => k.ValutaNavigation)
                .FirstOrDefaultAsync(k => k.Id == id.Value);
            if (kontoutdrag == null)
            {
                return NotFound();
            }

            return View(kontoutdrag);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kontoutdrag = await _context.Kontoutdrag.FindAsync(id);
            if (kontoutdrag == null)
            {
                return NotFound();
            }

            _context.Kontoutdrag.Remove(kontoutdrag);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateValuta(Kontoutdrag kontoutdrag)
        {
            if (kontoutdrag.ValutaKod != null &&
                !await _context.Valuta.AnyAsync(v => v.Kod == kontoutdrag.ValutaKod))
            {
                ModelState.AddModelError(nameof(kontoutdrag.ValutaKod), "Välj en giltig valuta.");
            }
        }

        private async Task PopulateValutaOptions(string selectedValutaKod = null)
        {
            ViewData["ValutaKod"] = new SelectList(
                await _context.Valuta.OrderBy(v => v.Kod).ToListAsync(),
                "Kod",
                "Benamning",
                selectedValutaKod);
        }
    }
}
