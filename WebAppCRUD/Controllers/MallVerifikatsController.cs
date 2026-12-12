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
    public class MallVerifikatsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: MallVerifikats
        public async Task<IActionResult> Index()
        {
            return View(await _context.MallVerifikat.ToListAsync());
        }

        // GET: MallVerifikats/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mallVerifikat = await _context.MallVerifikat
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Kortkod == id);
            if (mallVerifikat == null)
            {
                return NotFound();
            }

            return View(mallVerifikat);
        }

        // GET: MallVerifikats/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MallVerifikats/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kortkod,Konto100Proc,OmDebet100Proc,Anvands,Frekvens,Belopp100Proc,OmKundnrSpec")] MallVerifikat mallVerifikat)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mallVerifikat);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mallVerifikat);
        }

        // GET: MallVerifikats/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mallVerifikat = await _context.MallVerifikat
                .Include(m => m.MallTransaktioners)
                .FirstOrDefaultAsync(m => m.Kortkod == id);
            if (mallVerifikat == null)
            {
                return NotFound();
            }
            PopulateEditViewData(mallVerifikat);
            return View(mallVerifikat);
        }

        // POST: MallVerifikats/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("Kortkod,Konto100Proc,OmDebet100Proc,Anvands,Frekvens,Belopp100Proc,OmKundnrSpec")] MallVerifikat mallVerifikat,
            [Bind("Id,Radnummer,DebetProc,KreditProc,Konto,Kostnadsbarare")] List<MallTransaktioner> mallTransaktioners,
            bool createMallTransaktion = false,
            int? newRadnummer = null,
            decimal? newDebetProc = null,
            decimal? newKreditProc = null,
            string newKonto = null,
            string newKostnadsbarare = null)
        {
            if (id != mallVerifikat.Kortkod)
            {
                return NotFound();
            }

            var existingMallVerifikat = await _context.MallVerifikat
                .Include(m => m.MallTransaktioners)
                .FirstOrDefaultAsync(m => m.Kortkod == id);
            if (existingMallVerifikat == null)
            {
                return NotFound();
            }

            mallTransaktioners ??= [];
            var existingRows = existingMallVerifikat.MallTransaktioners.ToDictionary(m => m.Id);
            if (mallTransaktioners.Count != existingRows.Count ||
                mallTransaktioners.Select(m => m.Id).Distinct().Count() != mallTransaktioners.Count ||
                mallTransaktioners.Any(m => !existingRows.ContainsKey(m.Id)))
            {
                return BadRequest();
            }

            var rowNumbers = new HashSet<int>();
            foreach (var (submittedRow, index) in mallTransaktioners.Select((row, index) => (row, index)))
            {
                if (!submittedRow.Radnummer.HasValue || submittedRow.Radnummer <= 0 || !rowNumbers.Add(submittedRow.Radnummer.Value))
                {
                    ModelState.AddModelError($"MallTransaktioners[{index}].Radnummer", "Ange ett unikt radnummer större än noll.");
                }
                if (string.IsNullOrWhiteSpace(submittedRow.Konto) || !await _context.Konto.AnyAsync(k => k.Kontonummer == submittedRow.Konto))
                {
                    ModelState.AddModelError($"MallTransaktioners[{index}].Konto", "Välj ett giltigt konto.");
                }
                if (submittedRow.Kostnadsbarare != null && !await _context.Kostnadsbarare.AnyAsync(k => k.Id == submittedRow.Kostnadsbarare))
                {
                    ModelState.AddModelError($"MallTransaktioners[{index}].Kostnadsbarare", "Välj en giltig kostnadsbärare.");
                }
            }

            if (createMallTransaktion)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0 || !rowNumbers.Add(newRadnummer.Value))
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett unikt radnummer större än noll.");
                }
                if (string.IsNullOrWhiteSpace(newKonto) || !await _context.Konto.AnyAsync(k => k.Kontonummer == newKonto))
                {
                    ModelState.AddModelError("newKonto", "Välj ett giltigt konto.");
                }
                if (newKostnadsbarare != null && !await _context.Kostnadsbarare.AnyAsync(k => k.Id == newKostnadsbarare))
                {
                    ModelState.AddModelError("newKostnadsbarare", "Välj en giltig kostnadsbärare.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingMallVerifikat).CurrentValues.SetValues(mallVerifikat);

                foreach (var submittedRow in mallTransaktioners)
                {
                    var existingRow = existingRows[submittedRow.Id];
                    existingRow.Radnummer = submittedRow.Radnummer;
                    existingRow.DebetProc = submittedRow.DebetProc;
                    existingRow.KreditProc = submittedRow.KreditProc;
                    existingRow.Konto = submittedRow.Konto;
                    existingRow.Kostnadsbarare = submittedRow.Kostnadsbarare;
                    existingRow.Kortkod = id;
                }

                if (createMallTransaktion)
                {
                    existingMallVerifikat.MallTransaktioners.Add(new MallTransaktioner
                    {
                        Kortkod = id,
                        Radnummer = newRadnummer,
                        DebetProc = newDebetProc,
                        KreditProc = newKreditProc,
                        Konto = newKonto,
                        Kostnadsbarare = newKostnadsbarare
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MallVerifikatExists(mallVerifikat.Kortkod))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createMallTransaktion
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            mallVerifikat.MallTransaktioners = mallTransaktioners;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewDebetProc"] = newDebetProc;
            ViewData["NewKreditProc"] = newKreditProc;
            ViewData["NewKonto"] = newKonto;
            ViewData["NewKostnadsbarare"] = newKostnadsbarare;
            PopulateEditViewData(mallVerifikat);
            return View(mallVerifikat);
        }

        private void PopulateEditViewData(MallVerifikat mallVerifikat)
        {
            ViewData["Konto100Proc"] = new SelectList(_context.Konto.OrderBy(k => k.Kontonummer), "Kontonummer", "Kontonummer", mallVerifikat.Konto100Proc);
            ViewData["KontoOptions"] = new SelectList(_context.Konto.OrderBy(k => k.Kontonummer), "Kontonummer", "Kontonummer");
            ViewData["KostnadsbarareOptions"] = new SelectList(_context.Kostnadsbarare.OrderBy(k => k.Id), "Id", "Id");
        }

        // GET: MallVerifikats/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mallVerifikat = await _context.MallVerifikat
                .FirstOrDefaultAsync(m => m.Kortkod == id);
            if (mallVerifikat == null)
            {
                return NotFound();
            }

            return View(mallVerifikat);
        }

        // POST: MallVerifikats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var mallVerifikat = await _context.MallVerifikat.FindAsync(id);
            _context.MallVerifikat.Remove(mallVerifikat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MallVerifikatExists(string id)
        {
            return _context.MallVerifikat.Any(e => e.Kortkod == id);
        }
    }
}
