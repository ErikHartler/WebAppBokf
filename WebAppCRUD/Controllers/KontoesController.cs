using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;
namespace WebAppCRUD.Controllers
{
    public class KontoesController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Kontoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Konto
                .Include(k => k.SkattekodNavigation)
                .ToListAsync());
        }

        // GET: Kontoes/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konto = await _context.Konto
                .AsNoTracking()
                .Include(k => k.SkattekodNavigation)
                .FirstOrDefaultAsync(m => m.Kontonummer == id);
            if (konto == null)
            {
                return NotFound();
            }

            return View(konto);
        }

        // GET: Kontoes/Create
        public IActionResult Create()
        {
            PopulateSkattekodOptions();
            return View();
        }

        // POST: Kontoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kontonummer,Arsredovisningsrad,Benamning,IbDebetKr,IbKreditKr,OmDebet,Skattekonto,Skattekod")] Konto konto)
        {
            await ValidateSkattekod(konto);
            if (ModelState.IsValid)
            {
                _context.Add(konto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateSkattekodOptions(konto.Skattekod);
            return View(konto);
        }

        // GET: Kontoes/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konto = await _context.Konto.FindAsync(id);
            if (konto == null)
            {
                return NotFound();
            }
            PopulateSkattekodOptions(konto.Skattekod);
            return View(konto);
        }

        // POST: Kontoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Kontonummer,Arsredovisningsrad,Benamning,IbDebetKr,IbKreditKr,OmDebet,Skattekonto,Skattekod")] Konto konto)
        {
            if (id != konto.Kontonummer)
            {
                return NotFound();
            }

            await ValidateSkattekod(konto);
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(konto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KontoExists(konto.Kontonummer))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateSkattekodOptions(konto.Skattekod);
            return View(konto);
        }

        // GET: Kontoes/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konto = await _context.Konto
                .Include(k => k.SkattekodNavigation)
                .FirstOrDefaultAsync(m => m.Kontonummer == id);
            if (konto == null)
            {
                return NotFound();
            }

            return View(konto);
        }

        // POST: Kontoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var konto = await _context.Konto.FindAsync(id);
            _context.Konto.Remove(konto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateSkattekod(Konto konto)
        {
            if (konto.Skattekod != null &&
                !await _context.Skattedeklarationskod.AnyAsync(s => s.Kod == konto.Skattekod))
            {
                ModelState.AddModelError(nameof(konto.Skattekod), "Välj en giltig skattedeklarationskod.");
            }
        }

        private void PopulateSkattekodOptions(string selectedSkattekod = null)
        {
            ViewData["Skattekod"] = new SelectList(
                _context.Skattedeklarationskod.OrderBy(s => s.Kod), "Kod", "Benamning", selectedSkattekod);
        }

        private bool KontoExists(string id)
        {
            return _context.Konto.Any(e => e.Kontonummer == id);
        }
    }
}
