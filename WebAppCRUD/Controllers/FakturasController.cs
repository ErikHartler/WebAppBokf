using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace WebAppCRUD.Controllers
{
    public class FakturasController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Fakturas
        public async Task<IActionResult> Index()
        {
            var bokforingContext = _context.Faktura.Include(f => f.KundnummerNavigation);
            return View(await bokforingContext.ToListAsync());
        }

        // GET: Fakturas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var faktura = await _context.Faktura
                .Include(f => f.KundnummerNavigation)
                .FirstOrDefaultAsync(m => m.Fakturanummer == id);
            if (faktura == null)
            {
                return NotFound();
            }

            return View(faktura);
        }

        // GET: Fakturas/Create
        public IActionResult Create()
        {
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer");
            return View();
        }

        // POST: Fakturas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Fakturanummer,Fakturadatum,Forfallodatum,Utskriftsdatum,Kundnummer,Kundnamn,Box,Postnummer,Ort,BeloppExklMoms,MomsKr,BeloppInklMomsKr,BetaltKr,Betaldatum,VarReferens,ErRefForN,Kommentar,ErRefEfterN,Villkor,Momssats,VerNr,Paminnelse1,Paminnelse2,Inkasso,UtestaendeFordr,Coadress,Land,Godkann,Projekt,ProjektId")] Faktura faktura)
        {
            if (ModelState.IsValid)
            {
                _context.Add(faktura);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer", faktura.Kundnummer);
            return View(faktura);
        }

        // GET: Fakturas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var faktura = await _context.Faktura
                .Include(f => f.Fakturarads)
                .FirstOrDefaultAsync(f => f.Fakturanummer == id);
            if (faktura == null)
            {
                return NotFound();
            }
            PopulateEditViewData(faktura);
            return View(faktura);
        }

        // POST: Fakturas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Fakturanummer,Fakturadatum,Forfallodatum,Utskriftsdatum,Kundnummer,Kundnamn,Box,Postnummer,Ort,BeloppExklMoms,MomsKr,BeloppInklMomsKr,BetaltKr,Betaldatum,VarReferens,ErRefForN,Kommentar,ErRefEfterN,Villkor,Momssats,VerNr,Paminnelse1,Paminnelse2,Inkasso,UtestaendeFordr,Coadress,Land,Godkann,Projekt,ProjektId")] Faktura faktura,
            [Bind("Id,Radnummer,ProduktTjanst,Enhetspris,Enhet,SummaKr,Antal")] List<Fakturarad> fakturarads,
            bool createFakturarad = false,
            int? newRadnummer = null,
            string newProduktTjanst = null,
            decimal? newEnhetspris = null,
            string newEnhet = null,
            decimal? newSummaKr = null,
            double? newAntal = null)
        {
            if (id != faktura.Fakturanummer)
            {
                return NotFound();
            }

            var existingFaktura = await _context.Faktura
                .Include(f => f.Fakturarads)
                .FirstOrDefaultAsync(f => f.Fakturanummer == id);
            if (existingFaktura == null)
            {
                return NotFound();
            }

            fakturarads ??= new List<Fakturarad>();
            var existingRows = existingFaktura.Fakturarads.ToDictionary(r => r.Id);
            if (fakturarads.Count != existingRows.Count ||
                fakturarads.Select(r => r.Id).Distinct().Count() != fakturarads.Count ||
                fakturarads.Any(r => !existingRows.ContainsKey(r.Id)))
            {
                return BadRequest();
            }

            var rowNumbers = new HashSet<int>();
            foreach (var (submittedRow, index) in fakturarads.Select((row, index) => (row, index)))
            {
                if (!submittedRow.Radnummer.HasValue || submittedRow.Radnummer <= 0 || !rowNumbers.Add(submittedRow.Radnummer.Value))
                {
                    ModelState.AddModelError($"Fakturarads[{index}].Radnummer", "Ange ett unikt radnummer större än noll.");
                }
                if (string.IsNullOrWhiteSpace(submittedRow.ProduktTjanst) || submittedRow.ProduktTjanst.Length > 50)
                {
                    ModelState.AddModelError($"Fakturarads[{index}].ProduktTjanst", "Ange en produkt eller tjänst på högst 50 tecken.");
                }
                if (string.IsNullOrWhiteSpace(submittedRow.Enhet) || !await _context.Enhet.AnyAsync(e => e.Kod == submittedRow.Enhet))
                {
                    ModelState.AddModelError($"Fakturarads[{index}].Enhet", "Välj en giltig enhet.");
                }
            }

            if (createFakturarad)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0 || !rowNumbers.Add(newRadnummer.Value))
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett unikt radnummer större än noll.");
                }
                if (string.IsNullOrWhiteSpace(newProduktTjanst) || newProduktTjanst.Length > 50)
                {
                    ModelState.AddModelError("newProduktTjanst", "Ange en produkt eller tjänst på högst 50 tecken.");
                }
                if (!newEnhetspris.HasValue)
                {
                    ModelState.AddModelError("newEnhetspris", "Ange ett enhetspris.");
                }
                if (string.IsNullOrWhiteSpace(newEnhet) || !await _context.Enhet.AnyAsync(e => e.Kod == newEnhet))
                {
                    ModelState.AddModelError("newEnhet", "Välj en giltig enhet.");
                }
                if (!newSummaKr.HasValue)
                {
                    ModelState.AddModelError("newSummaKr", "Ange ett belopp.");
                }
                if (!newAntal.HasValue)
                {
                    ModelState.AddModelError("newAntal", "Ange ett antal.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingFaktura).CurrentValues.SetValues(faktura);

                foreach (var submittedRow in fakturarads)
                {
                    var existingRow = existingRows[submittedRow.Id];
                    existingRow.Radnummer = submittedRow.Radnummer;
                    existingRow.ProduktTjanst = submittedRow.ProduktTjanst;
                    existingRow.Enhetspris = submittedRow.Enhetspris;
                    existingRow.Enhet = submittedRow.Enhet;
                    existingRow.SummaKr = submittedRow.SummaKr;
                    existingRow.Antal = submittedRow.Antal;
                    existingRow.Fakturanummer = id;
                }

                if (createFakturarad)
                {
                    existingFaktura.Fakturarads.Add(new Fakturarad
                    {
                        Fakturanummer = id,
                        Radnummer = newRadnummer,
                        ProduktTjanst = newProduktTjanst,
                        Enhetspris = newEnhetspris.Value,
                        Enhet = newEnhet,
                        SummaKr = newSummaKr.Value,
                        Antal = newAntal.Value
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FakturaExists(faktura.Fakturanummer))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createFakturarad
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            faktura.Fakturarads = fakturarads;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewProduktTjanst"] = newProduktTjanst;
            ViewData["NewEnhetspris"] = newEnhetspris;
            ViewData["NewEnhet"] = newEnhet;
            ViewData["NewSummaKr"] = newSummaKr;
            ViewData["NewAntal"] = newAntal;
            PopulateEditViewData(faktura);
            return View(faktura);
        }

        private void PopulateEditViewData(Faktura faktura)
        {
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer", faktura.Kundnummer);
            ViewData["Land"] = new SelectList(_context.Landskod, "Kod", "Land", faktura.Land);
            ViewData["ProjektId"] = new SelectList(_context.Projekt, "Projektnr", "Projektnr", faktura.ProjektId);
            ViewData["EnhetOptions"] = new SelectList(_context.Enhet.OrderBy(e => e.Kod), "Kod", "Kod");
        }

        // GET: Fakturas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var faktura = await _context.Faktura
                .Include(f => f.KundnummerNavigation)
                .FirstOrDefaultAsync(m => m.Fakturanummer == id);
            if (faktura == null)
            {
                return NotFound();
            }

            return View(faktura);
        }

        // POST: Fakturas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var faktura = await _context.Faktura.FindAsync(id);
            _context.Faktura.Remove(faktura);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FakturaExists(int id)
        {
            return _context.Faktura.Any(e => e.Fakturanummer == id);
        }
    }
}
