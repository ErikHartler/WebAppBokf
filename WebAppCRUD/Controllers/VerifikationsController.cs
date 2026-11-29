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
    public class VerifikationsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Verifikations
        public async Task<IActionResult> Index()
        {
            var bokforingContext = _context.Verifikation.Include(v => v.FakturanrNavigation).Include(v => v.KundnummerNavigation);
            return View(await bokforingContext.ToListAsync());
        }

        // GET: Verifikations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verifikation = await _context.Verifikation
                .Include(v => v.FakturanrNavigation)
                .Include(v => v.KundnummerNavigation)
                .Include(v => v.Transaktions)
                .FirstOrDefaultAsync(m => m.Verifikationsnummer == id);
            if (verifikation == null)
            {
                return NotFound();
            }

            return View(verifikation);
        }

        // GET: Verifikations/Create
        public IActionResult Create()
        {
            ViewData["Fakturanr"] = new SelectList(_context.Faktura, "Fakturanummer", "Fakturanummer");
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer");
            return View();
        }

        // POST: Verifikations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Verifikation1,Beskrivning,Transaktionsdatum,DebetKr,KreditKr,Bokforingsdatum,Kundnummer,Fakturanr")] Verifikation verifikation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(verifikation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Fakturanr"] = new SelectList(_context.Faktura, "Fakturanummer", "Fakturanummer", verifikation.Fakturanr);
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer", verifikation.Kundnummer);
            return View(verifikation);
        }

        // GET: Verifikations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var verifikation = await _context.Verifikation.FindAsync(id);
            var verifikation = await _context.Verifikation
               .Include(v => v.FakturanrNavigation)
               .Include(v => v.KundnummerNavigation)
               .Include(v => v.Transaktions)
               .FirstOrDefaultAsync(m => m.Verifikationsnummer == id);
            if (verifikation == null)
            {
                return NotFound();
            }
            PopulateEditViewData(verifikation);
            return View(verifikation);
        }

        // POST: Verifikations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Verifikationsnummer,Beskrivning,Transaktionsdatum,DebetKr,KreditKr,Bokforingsdatum,Kundnummer,Fakturanr")] Verifikation verifikation,
            [Bind("Id,Radnummer,DebetKr,Konto,Kostnadsbarare,KreditKr")] List<Transaktion> transaktions,
            bool createTransaktion = false,
            int? newRadnummer = null,
            decimal? newDebetKr = null,
            decimal? newKreditKr = null,
            string newKonto = null,
            string newKostnadsbarare = null)
        {
            if (id != verifikation.Verifikationsnummer)
            {
                return NotFound();
            }

            var existingVerifikation = await _context.Verifikation
                .Include(v => v.Transaktions)
                .FirstOrDefaultAsync(v => v.Verifikationsnummer == id);
            if (existingVerifikation == null)
            {
                return NotFound();
            }

            transaktions ??= new List<Transaktion>();
            var existingTransactions = existingVerifikation.Transaktions.ToDictionary(t => t.Id);
            if (transaktions.Count != existingTransactions.Count ||
                transaktions.Select(t => t.Id).Distinct().Count() != transaktions.Count ||
                transaktions.Any(t => !existingTransactions.ContainsKey(t.Id)))
            {
                return BadRequest();
            }

            if (createTransaktion)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0)
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett radnummer större än noll.");
                }
                if (string.IsNullOrWhiteSpace(newKonto) || !await _context.Konto.AnyAsync(k => k.Kontonummer == newKonto))
                {
                    ModelState.AddModelError("newKonto", "Välj ett giltigt konto.");
                }
                if (newKostnadsbarare != null && !await _context.Kostnadsbarare.AnyAsync(k => k.Id == newKostnadsbarare))
                {
                    ModelState.AddModelError("newKostnadsbarare", "Välj en giltig kostnadsbärare.");
                }
                if (await _context.Transaktion.AnyAsync(t => t.Verifikation == id && t.Radnummer == newRadnummer))
                {
                    ModelState.AddModelError("newRadnummer", "Radnumret används redan för denna verifikation.");
                }
            }

            if (ModelState.IsValid)
            {
                existingVerifikation.Beskrivning = verifikation.Beskrivning;
                existingVerifikation.Transaktionsdatum = verifikation.Transaktionsdatum;
                existingVerifikation.DebetKr = verifikation.DebetKr;
                existingVerifikation.KreditKr = verifikation.KreditKr;
                existingVerifikation.Bokforingsdatum = verifikation.Bokforingsdatum;
                existingVerifikation.Kundnummer = verifikation.Kundnummer;
                existingVerifikation.Fakturanr = verifikation.Fakturanr;

                foreach (var submittedTransaction in transaktions)
                {
                    var existingTransaction = existingTransactions[submittedTransaction.Id];
                    existingTransaction.Radnummer = submittedTransaction.Radnummer;
                    existingTransaction.DebetKr = submittedTransaction.DebetKr;
                    existingTransaction.KreditKr = submittedTransaction.KreditKr;
                    existingTransaction.Konto = submittedTransaction.Konto;
                    existingTransaction.Kostnadsbarare = submittedTransaction.Kostnadsbarare;
                    existingTransaction.Verifikation = id;
                }

                if (createTransaktion)
                {
                    existingVerifikation.Transaktions.Add(new Transaktion
                    {
                        Verifikation = id,
                        Radnummer = newRadnummer.Value,
                        Konto = newKonto,
                        DebetKr = newDebetKr,
                        KreditKr = newKreditKr,
                        Kostnadsbarare = newKostnadsbarare
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VerifikationExists(verifikation.Verifikationsnummer))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createTransaktion
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            verifikation.Transaktions = transaktions;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewDebetKr"] = newDebetKr;
            ViewData["NewKreditKr"] = newKreditKr;
            ViewData["NewKonto"] = newKonto;
            ViewData["NewKostnadsbarare"] = newKostnadsbarare;
            PopulateEditViewData(verifikation);
            return View(verifikation);
        }

        private void PopulateEditViewData(Verifikation verifikation)
        {
            ViewData["Fakturanr"] = new SelectList(_context.Faktura, "Fakturanummer", "Fakturanummer", verifikation.Fakturanr);
            ViewData["Kundnummer"] = new SelectList(_context.Kund, "Kundnummer", "Kundnummer", verifikation.Kundnummer);
            ViewData["KontoOptions"] = new SelectList(_context.Konto.OrderBy(k => k.Kontonummer), "Kontonummer", "Kontonummer");
            ViewData["KostnadsbarareOptions"] = new SelectList(_context.Kostnadsbarare.OrderBy(k => k.Id), "Id", "Id");
        }

        // GET: Verifikations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verifikation = await _context.Verifikation
                .Include(v => v.FakturanrNavigation)
                .Include(v => v.KundnummerNavigation)
                .FirstOrDefaultAsync(m => m.Verifikationsnummer == id);
            if (verifikation == null)
            {
                return NotFound();
            }

            return View(verifikation);
        }

        // POST: Verifikations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var verifikation = await _context.Verifikation.FindAsync(id);
            _context.Verifikation.Remove(verifikation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VerifikationExists(int id)
        {
            return _context.Verifikation.Any(e => e.Verifikationsnummer == id);
        }
    }
}
