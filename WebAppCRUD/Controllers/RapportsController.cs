using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;
namespace WebAppCRUD.Controllers
{
    public class RapportsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Rapports
        public async Task<IActionResult> Index()
        {
            return View(await _context.Rapport.ToListAsync());
        }

        // GET: Rapports/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rapport = await _context.Rapport
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Rapport1 == id);
            if (rapport == null)
            {
                return NotFound();
            }

            return View(rapport);
        }

        // GET: Rapports/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rapports/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Rapport1,Benamning,OmTeckenvandning,OmKol2Ib,Kommentar")] Rapport rapport)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rapport);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rapport);
        }

        // GET: Rapports/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rapport = await _context.Rapport
                .Include(r => r.RapportRads)
                .FirstOrDefaultAsync(r => r.Rapport1 == id);
            if (rapport == null)
            {
                return NotFound();
            }
            PopulateEditViewData();
            return View(rapport);
        }

        // POST: Rapports/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("Rapport1,Benamning,OmTeckenvandning,OmKol2Ib,Kommentar")] Rapport rapport,
            [Bind("Id,Radnummer,KontoFrom,KontoTom,RadFromTom,Radbenamning,OmAdderaIb")] List<RapportRad> rapportRads,
            bool createRapportRad = false,
            double? newRadnummer = null,
            string newKontoFrom = null,
            string newKontoTom = null,
            string newRadFromTom = null,
            string newRadbenamning = null,
            bool newOmAdderaIb = false)
        {
            if (id != rapport.Rapport1)
            {
                return NotFound();
            }

            var existingRapport = await _context.Rapport
                .Include(r => r.RapportRads)
                .FirstOrDefaultAsync(r => r.Rapport1 == id);
            if (existingRapport == null)
            {
                return NotFound();
            }

            rapportRads ??= [];
            var existingRows = existingRapport.RapportRads.ToDictionary(r => r.Id);
            if (rapportRads.Count != existingRows.Count ||
                rapportRads.Select(r => r.Id).Distinct().Count() != rapportRads.Count ||
                rapportRads.Any(r => !existingRows.ContainsKey(r.Id)))
            {
                return BadRequest();
            }

            foreach (var (submittedRow, index) in rapportRads.Select((row, index) => (row, index)))
            {
                if (rapportRads.Any(otherRow => otherRow.Id != submittedRow.Id && otherRow.Radnummer == submittedRow.Radnummer))
                {
                    ModelState.AddModelError($"RapportRads[{index}].Radnummer", "Radnumret får inte förekomma flera gånger i rapporten.");
                }
                if (submittedRow.KontoFrom != null && !await _context.Konto.AnyAsync(k => k.Kontonummer == submittedRow.KontoFrom))
                {
                    ModelState.AddModelError($"RapportRads[{index}].KontoFrom", "Välj ett giltigt konto.");
                }
                if (submittedRow.KontoTom != null && !await _context.Konto.AnyAsync(k => k.Kontonummer == submittedRow.KontoTom))
                {
                    ModelState.AddModelError($"RapportRads[{index}].KontoTom", "Välj ett giltigt konto.");
                }
            }

            if (createRapportRad)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0)
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett radnummer större än noll.");
                }
                if (newKontoFrom != null && !await _context.Konto.AnyAsync(k => k.Kontonummer == newKontoFrom))
                {
                    ModelState.AddModelError("newKontoFrom", "Välj ett giltigt konto.");
                }
                if (newKontoTom != null && !await _context.Konto.AnyAsync(k => k.Kontonummer == newKontoTom))
                {
                    ModelState.AddModelError("newKontoTom", "Välj ett giltigt konto.");
                }
                if (await _context.RapportRad.AnyAsync(r => r.Rapport == id && r.Radnummer == newRadnummer))
                {
                    ModelState.AddModelError("newRadnummer", "Radnumret används redan i rapporten.");
                }
            }

            if (ModelState.IsValid)
            {
                existingRapport.Benamning = rapport.Benamning;
                existingRapport.OmTeckenvandning = rapport.OmTeckenvandning;
                existingRapport.OmKol2Ib = rapport.OmKol2Ib;
                existingRapport.Kommentar = rapport.Kommentar;

                foreach (var submittedRow in rapportRads)
                {
                    var existingRow = existingRows[submittedRow.Id];
                    existingRow.Radnummer = submittedRow.Radnummer;
                    existingRow.KontoFrom = submittedRow.KontoFrom;
                    existingRow.KontoTom = submittedRow.KontoTom;
                    existingRow.RadFromTom = submittedRow.RadFromTom;
                    existingRow.Radbenamning = submittedRow.Radbenamning;
                    existingRow.OmAdderaIb = submittedRow.OmAdderaIb;
                    existingRow.Rapport = id;
                }

                if (createRapportRad)
                {
                    existingRapport.RapportRads.Add(new RapportRad
                    {
                        Rapport = id,
                        Radnummer = newRadnummer.Value,
                        KontoFrom = newKontoFrom,
                        KontoTom = newKontoTom,
                        RadFromTom = newRadFromTom,
                        Radbenamning = newRadbenamning,
                        OmAdderaIb = newOmAdderaIb
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RapportExists(rapport.Rapport1))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createRapportRad
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            rapport.RapportRads = rapportRads;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewKontoFrom"] = newKontoFrom;
            ViewData["NewKontoTom"] = newKontoTom;
            ViewData["NewRadFromTom"] = newRadFromTom;
            ViewData["NewRadbenamning"] = newRadbenamning;
            ViewData["NewOmAdderaIb"] = newOmAdderaIb;
            PopulateEditViewData();
            return View(rapport);
        }

        private void PopulateEditViewData()
        {
            ViewData["KontoOptions"] = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(
                _context.Konto.OrderBy(k => k.Kontonummer), "Kontonummer", "Kontonummer");
        }

        // GET: Rapports/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rapport = await _context.Rapport
                .FirstOrDefaultAsync(m => m.Rapport1 == id);
            if (rapport == null)
            {
                return NotFound();
            }

            return View(rapport);
        }

        // POST: Rapports/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var rapport = await _context.Rapport.FindAsync(id);
            _context.Rapport.Remove(rapport);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RapportExists(string id)
        {
            return _context.Rapport.Any(e => e.Rapport1 == id);
        }
    }
}
