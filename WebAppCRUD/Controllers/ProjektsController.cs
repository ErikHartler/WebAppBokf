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
    public class ProjektsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Projekts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Projekt.ToListAsync());
        }

        // GET: Projekts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projekt = await _context.Projekt
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Projektnr == id);
            if (projekt == null)
            {
                return NotFound();
            }

            return View(projekt);
        }

        // GET: Projekts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Projekts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kundnr,StartFrom,Kod,Projektnr,Beskrivning,Projektledare,TillOchMed,Timpris,VarReferens,ErReferens")] Projekt projekt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projekt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(projekt);
        }

        // GET: Projekts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projekt = await _context.Projekt
                .Include(p => p.ProjektAktivitets)
                .FirstOrDefaultAsync(p => p.Projektnr == id);
            if (projekt == null)
            {
                return NotFound();
            }
            PopulateEditViewData();
            return View(projekt);
        }

        // POST: Projekts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Kundnr,StartFrom,Kod,Projektnr,Beskrivning,Projektledare,TillOchMed,Timpris,VarReferens,ErReferens")] Projekt projekt,
            [Bind("Id,Aktivitetsnummer,Leverantorsnummer,StartFrom,TillOchMed")] List<ProjektAktivitet> projektAktivitets,
            bool createProjektAktivitet = false,
            int? newAktivitetsnummer = null,
            int? newLeverantorsnummer = null,
            System.DateTime? newStartFrom = null,
            System.DateTime? newTillOchMed = null)
        {
            if (id != projekt.Projektnr)
            {
                return NotFound();
            }

            var existingProjekt = await _context.Projekt
                .Include(p => p.ProjektAktivitets)
                .FirstOrDefaultAsync(p => p.Projektnr == id);
            if (existingProjekt == null)
            {
                return NotFound();
            }

            projektAktivitets ??= [];
            var existingRows = existingProjekt.ProjektAktivitets.ToDictionary(a => a.Id);
            if (projektAktivitets.Count != existingRows.Count ||
                projektAktivitets.Select(a => a.Id).Distinct().Count() != projektAktivitets.Count ||
                projektAktivitets.Any(a => !existingRows.ContainsKey(a.Id)))
            {
                return BadRequest();
            }

            var activityNumbers = new HashSet<int?>();
            foreach (var (submittedActivity, index) in projektAktivitets.Select((activity, index) => (activity, index)))
            {
                if (!activityNumbers.Add(submittedActivity.Aktivitetsnummer))
                {
                    ModelState.AddModelError($"ProjektAktivitets[{index}].Aktivitetsnummer", "Aktivitetsnumret är redan använt i projektet.");
                }
                if (submittedActivity.Leverantorsnummer.HasValue &&
                    !await _context.Leverantor.AnyAsync(l => l.Leverantorsnummer == submittedActivity.Leverantorsnummer.Value))
                {
                    ModelState.AddModelError($"ProjektAktivitets[{index}].Leverantorsnummer", "Välj en giltig leverantör.");
                }
            }

            if (createProjektAktivitet)
            {
                if (!activityNumbers.Add(newAktivitetsnummer))
                {
                    ModelState.AddModelError("newAktivitetsnummer", "Aktivitetsnumret är redan använt i projektet.");
                }
                if (newLeverantorsnummer.HasValue &&
                    !await _context.Leverantor.AnyAsync(l => l.Leverantorsnummer == newLeverantorsnummer.Value))
                {
                    ModelState.AddModelError("newLeverantorsnummer", "Välj en giltig leverantör.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingProjekt).CurrentValues.SetValues(projekt);

                foreach (var submittedActivity in projektAktivitets)
                {
                    var existingActivity = existingRows[submittedActivity.Id];
                    existingActivity.Aktivitetsnummer = submittedActivity.Aktivitetsnummer;
                    existingActivity.Leverantorsnummer = submittedActivity.Leverantorsnummer;
                    existingActivity.StartFrom = submittedActivity.StartFrom;
                    existingActivity.TillOchMed = submittedActivity.TillOchMed;
                    existingActivity.Projektnummer = id;
                }

                if (createProjektAktivitet)
                {
                    existingProjekt.ProjektAktivitets.Add(new ProjektAktivitet
                    {
                        Projektnummer = id,
                        Aktivitetsnummer = newAktivitetsnummer,
                        Leverantorsnummer = newLeverantorsnummer,
                        StartFrom = newStartFrom,
                        TillOchMed = newTillOchMed
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjektExists(projekt.Projektnr))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createProjektAktivitet
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            projekt.ProjektAktivitets = projektAktivitets;
            ViewData["NewAktivitetsnummer"] = newAktivitetsnummer;
            ViewData["NewLeverantorsnummer"] = newLeverantorsnummer;
            ViewData["NewStartFrom"] = newStartFrom;
            ViewData["NewTillOchMed"] = newTillOchMed;
            PopulateEditViewData();
            return View(projekt);
        }

        private void PopulateEditViewData()
        {
            ViewData["LeverantorsnummerOptions"] = new SelectList(
                _context.Leverantor.OrderBy(l => l.Leverantorsnummer), "Leverantorsnummer", "Leverantorsnummer");
        }

        // GET: Projekts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projekt = await _context.Projekt
                .FirstOrDefaultAsync(m => m.Projektnr == id);
            if (projekt == null)
            {
                return NotFound();
            }

            return View(projekt);
        }

        // POST: Projekts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projekt = await _context.Projekt.FindAsync(id);
            _context.Projekt.Remove(projekt);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjektExists(int id)
        {
            return _context.Projekt.Any(e => e.Projektnr == id);
        }
    }
}
