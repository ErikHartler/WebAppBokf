using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;
namespace WebAppCRUD.Controllers
{
    public class PersonalfunktionsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Personalfunktions
        public async Task<IActionResult> Index()
        {
            return View(await _context.Personalfunktion.ToListAsync());
        }

        // GET: Personalfunktions/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalfunktion = await _context.Personalfunktion
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Funktion == id);
            if (personalfunktion == null)
            {
                return NotFound();
            }

            return View(personalfunktion);
        }

        // GET: Personalfunktions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personalfunktions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Personalfunktion1,Beskrivning")] Personalfunktion personalfunktion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(personalfunktion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(personalfunktion);
        }

        // GET: Personalfunktions/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalfunktion = await _context.Personalfunktion
                .Include(p => p.MenyvalPersFunkts)
                .FirstOrDefaultAsync(p => p.Funktion == id);
            if (personalfunktion == null)
            {
                return NotFound();
            }
            PopulateEditViewData();
            return View(personalfunktion);
        }

        // POST: Personalfunktions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("Personalfunktion1,Beskrivning")] Personalfunktion personalfunktion,
            [Bind("Id,Menyvalsnummer")] List<MenyvalPersFunkt> menyvalPersFunkts,
            bool createMenyvalPersFunkt = false,
            int? newMenyvalsnummer = null)
        {
            if (id != personalfunktion.Funktion)
            {
                return NotFound();
            }

            var existingPersonalfunktion = await _context.Personalfunktion
                .Include(p => p.MenyvalPersFunkts)
                .FirstOrDefaultAsync(p => p.Funktion == id);
            if (existingPersonalfunktion == null)
            {
                return NotFound();
            }

            menyvalPersFunkts ??= [];
            var existingRows = existingPersonalfunktion.MenyvalPersFunkts.ToDictionary(m => m.Id);
            if (menyvalPersFunkts.Count != existingRows.Count ||
                menyvalPersFunkts.Select(m => m.Id).Distinct().Count() != menyvalPersFunkts.Count ||
                menyvalPersFunkts.Any(m => !existingRows.ContainsKey(m.Id)))
            {
                return BadRequest();
            }

            var menuIds = new HashSet<int>();
            foreach (var (submittedRow, index) in menyvalPersFunkts.Select((row, index) => (row, index)))
            {
                if (!await _context.Menyval.AnyAsync(m => m.Menyvalsnr == submittedRow.Menyvalsnummer))
                {
                    ModelState.AddModelError($"MenyvalPersFunkts[{index}].Menyvalsnummer", "Välj ett giltigt menyval.");
                }
                if (!menuIds.Add(submittedRow.Menyvalsnummer))
                {
                    ModelState.AddModelError($"MenyvalPersFunkts[{index}].Menyvalsnummer", "Menyvalet är redan tilldelat denna funktion.");
                }
            }

            if (createMenyvalPersFunkt)
            {
                if (!newMenyvalsnummer.HasValue || !await _context.Menyval.AnyAsync(m => m.Menyvalsnr == newMenyvalsnummer))
                {
                    ModelState.AddModelError("newMenyvalsnummer", "Välj ett giltigt menyval.");
                }
                else if (!menuIds.Add(newMenyvalsnummer.Value))
                {
                    ModelState.AddModelError("newMenyvalsnummer", "Menyvalet är redan tilldelat denna funktion.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingPersonalfunktion).CurrentValues.SetValues(personalfunktion);

                foreach (var submittedRow in menyvalPersFunkts)
                {
                    var existingRow = existingRows[submittedRow.Id];
                    existingRow.Menyvalsnummer = submittedRow.Menyvalsnummer;
                    existingRow.Personalfunktion = id;
                }

                if (createMenyvalPersFunkt)
                {
                    existingPersonalfunktion.MenyvalPersFunkts.Add(new MenyvalPersFunkt
                    {
                        Personalfunktion = id,
                        Menyvalsnummer = newMenyvalsnummer.Value
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PersonalfunktionExists(personalfunktion.Funktion))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createMenyvalPersFunkt
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            personalfunktion.MenyvalPersFunkts = menyvalPersFunkts;
            ViewData["NewMenyvalsnummer"] = newMenyvalsnummer;
            PopulateEditViewData();
            return View(personalfunktion);
        }

        private void PopulateEditViewData()
        {
            ViewData["MenyvalOptions"] = new SelectList(
                _context.Menyval.OrderBy(m => m.Menyvalsnr), "Menyvalsnr", "Menyvalsnr");
        }

        // GET: Personalfunktions/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personalfunktion = await _context.Personalfunktion
                .FirstOrDefaultAsync(m => m.Funktion == id);
            if (personalfunktion == null)
            {
                return NotFound();
            }

            return View(personalfunktion);
        }

        // POST: Personalfunktions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var personalfunktion = await _context.Personalfunktion.FindAsync(id);
            _context.Personalfunktion.Remove(personalfunktion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PersonalfunktionExists(string id)
        {
            return _context.Personalfunktion.Any(e => e.Funktion == id);
        }
    }
}
