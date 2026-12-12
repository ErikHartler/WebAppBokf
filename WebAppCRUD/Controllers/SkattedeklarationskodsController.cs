using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;

namespace WebAppCRUD.Controllers
{
    public class SkattedeklarationskodsController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            return View(await _context.Skattedeklarationskod.OrderBy(s => s.Kod).ToListAsync());
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var skattekod = await _context.Skattedeklarationskod.AsNoTracking().FirstOrDefaultAsync(s => s.Kod == id);
            if (skattekod == null)
            {
                return NotFound();
            }

            return View(skattekod);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kod,Benamning,FaltKod")] Skattedeklarationskod skattekod)
        {
            if (await _context.Skattedeklarationskod.AnyAsync(s => s.Benamning == skattekod.Benamning))
            {
                ModelState.AddModelError(nameof(skattekod.Benamning), "Benämningen måste vara unik.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(skattekod);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(skattekod);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var skattekod = await _context.Skattedeklarationskod.FindAsync(id);
            if (skattekod == null)
            {
                return NotFound();
            }

            return View(skattekod);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Kod,Benamning,FaltKod")] Skattedeklarationskod skattekod)
        {
            if (id != skattekod.Kod)
            {
                return NotFound();
            }

            if (await _context.Skattedeklarationskod.AnyAsync(s => s.Kod != id && s.Benamning == skattekod.Benamning))
            {
                ModelState.AddModelError(nameof(skattekod.Benamning), "Benämningen måste vara unik.");
            }

            if (!ModelState.IsValid)
            {
                return View(skattekod);
            }

            var existingSkattekod = await _context.Skattedeklarationskod.FindAsync(id);
            if (existingSkattekod == null)
            {
                return NotFound();
            }

            existingSkattekod.Benamning = skattekod.Benamning;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var skattekod = await _context.Skattedeklarationskod.FirstOrDefaultAsync(s => s.Kod == id);
            if (skattekod == null)
            {
                return NotFound();
            }

            return View(skattekod);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var skattekod = await _context.Skattedeklarationskod.FindAsync(id);
            if (skattekod == null)
            {
                return NotFound();
            }

            _context.Skattedeklarationskod.Remove(skattekod);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
