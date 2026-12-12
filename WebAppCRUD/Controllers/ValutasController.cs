using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;

namespace WebAppCRUD.Controllers
{
    public class ValutasController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            return View(await _context.Valuta.OrderBy(v => v.Kod).ToListAsync());
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var valuta = await _context.Valuta.AsNoTracking().FirstOrDefaultAsync(v => v.Kod == id);
            if (valuta == null)
            {
                return NotFound();
            }

            return View(valuta);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kod,Benamning")] Valuta valuta)
        {
            if (await _context.Valuta.AnyAsync(v => v.Benamning == valuta.Benamning))
            {
                ModelState.AddModelError(nameof(valuta.Benamning), "Benämningen måste vara unik.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(valuta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(valuta);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var valuta = await _context.Valuta.FindAsync(id);
            if (valuta == null)
            {
                return NotFound();
            }

            return View(valuta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Kod,Benamning")] Valuta valuta)
        {
            if (id != valuta.Kod)
            {
                return NotFound();
            }

            if (await _context.Valuta.AnyAsync(v => v.Kod != id && v.Benamning == valuta.Benamning))
            {
                ModelState.AddModelError(nameof(valuta.Benamning), "Benämningen måste vara unik.");
            }

            if (!ModelState.IsValid)
            {
                return View(valuta);
            }

            var existingValuta = await _context.Valuta.FindAsync(id);
            if (existingValuta == null)
            {
                return NotFound();
            }

            existingValuta.Benamning = valuta.Benamning;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var valuta = await _context.Valuta.FirstOrDefaultAsync(v => v.Kod == id);
            if (valuta == null)
            {
                return NotFound();
            }

            return View(valuta);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var valuta = await _context.Valuta.FindAsync(id);
            if (valuta == null)
            {
                return NotFound();
            }

            _context.Valuta.Remove(valuta);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
