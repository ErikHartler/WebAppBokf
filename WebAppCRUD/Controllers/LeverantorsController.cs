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
    public class LeverantorsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Leverantors
        public async Task<IActionResult> Index()
        {
            var bokforingContext = _context.Leverantor.Include(l => l.LandNavigation);
            return View(await bokforingContext.ToListAsync());
        }

        // GET: Leverantors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leverantor = await _context.Leverantor
                .Include(l => l.LandNavigation)
                .FirstOrDefaultAsync(m => m.Leverantorsnummer == id);
            if (leverantor == null)
            {
                return NotFound();
            }

            return View(leverantor);
        }

        // GET: Leverantors/Create
        public IActionResult Create()
        {
            ViewData["Land"] = new SelectList(_context.Landskod, "Landskod1", "Landskod1");
            return View();
        }

        // POST: Leverantors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Leverantorsnummer,Namn,Adress,Postnummer,Ort,Land,Telefonnummer,Telefax")] Leverantor leverantor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(leverantor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Land"] = new SelectList(_context.Landskod, "Landskod1", "Landskod1", leverantor.Land);
            return View(leverantor);
        }

        // GET: Leverantors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leverantor = await _context.Leverantor
                .Include(l => l.KontaktpersonLeverantors)
                .FirstOrDefaultAsync(l => l.Leverantorsnummer == id);
            if (leverantor == null)
            {
                return NotFound();
            }
            PopulateEditViewData(leverantor);
            return View(leverantor);
        }

        // POST: Leverantors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Leverantorsnummer,Namn,Adress,Postnummer,Ort,Land,Telefonnummer,Telefax")] Leverantor leverantor,
            [Bind("Id,Radnummer,Fornamn,Efternamn,TelefonDirekt,TelefonHem,TelefonMobil")] List<KontaktpersonLeverantor> kontaktpersonLeverantors,
            bool createKontaktperson = false,
            int? newRadnummer = null,
            string newFornamn = null,
            string newEfternamn = null,
            string newTelefonDirekt = null,
            string newTelefonHem = null,
            string newTelefonMobil = null)
        {
            if (id != leverantor.Leverantorsnummer)
            {
                return NotFound();
            }

            var existingLeverantor = await _context.Leverantor
                .Include(l => l.KontaktpersonLeverantors)
                .FirstOrDefaultAsync(l => l.Leverantorsnummer == id);
            if (existingLeverantor == null)
            {
                return NotFound();
            }

            kontaktpersonLeverantors ??= new List<KontaktpersonLeverantor>();
            var existingContacts = existingLeverantor.KontaktpersonLeverantors.ToDictionary(k => k.Id);
            if (kontaktpersonLeverantors.Count != existingContacts.Count ||
                kontaktpersonLeverantors.Select(k => k.Id).Distinct().Count() != kontaktpersonLeverantors.Count ||
                kontaktpersonLeverantors.Any(k => !existingContacts.ContainsKey(k.Id)))
            {
                return BadRequest();
            }

            var rowNumbers = new HashSet<int>();
            foreach (var (submittedContact, index) in kontaktpersonLeverantors.Select((contact, index) => (contact, index)))
            {
                if (submittedContact.Radnummer <= 0 || !rowNumbers.Add(submittedContact.Radnummer))
                {
                    ModelState.AddModelError($"KontaktpersonLeverantors[{index}].Radnummer", "Ange ett unikt radnummer större än noll.");
                }
                ValidateContactFieldLength(submittedContact.Fornamn, 30, $"KontaktpersonLeverantors[{index}].Fornamn");
                ValidateContactFieldLength(submittedContact.Efternamn, 30, $"KontaktpersonLeverantors[{index}].Efternamn");
                ValidateContactFieldLength(submittedContact.TelefonDirekt, 255, $"KontaktpersonLeverantors[{index}].TelefonDirekt");
                ValidateContactFieldLength(submittedContact.TelefonHem, 255, $"KontaktpersonLeverantors[{index}].TelefonHem");
                ValidateContactFieldLength(submittedContact.TelefonMobil, 255, $"KontaktpersonLeverantors[{index}].TelefonMobil");
            }

            if (createKontaktperson)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0 || !rowNumbers.Add(newRadnummer.Value))
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett unikt radnummer större än noll.");
                }
                ValidateContactFieldLength(newFornamn, 30, "newFornamn");
                ValidateContactFieldLength(newEfternamn, 30, "newEfternamn");
                ValidateContactFieldLength(newTelefonDirekt, 255, "newTelefonDirekt");
                ValidateContactFieldLength(newTelefonHem, 255, "newTelefonHem");
                ValidateContactFieldLength(newTelefonMobil, 255, "newTelefonMobil");
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingLeverantor).CurrentValues.SetValues(leverantor);

                foreach (var submittedContact in kontaktpersonLeverantors)
                {
                    var existingContact = existingContacts[submittedContact.Id];
                    existingContact.Radnummer = submittedContact.Radnummer;
                    existingContact.Fornamn = submittedContact.Fornamn;
                    existingContact.Efternamn = submittedContact.Efternamn;
                    existingContact.TelefonDirekt = submittedContact.TelefonDirekt;
                    existingContact.TelefonHem = submittedContact.TelefonHem;
                    existingContact.TelefonMobil = submittedContact.TelefonMobil;
                    existingContact.Leverantorsnummer = id;
                }

                if (createKontaktperson)
                {
                    existingLeverantor.KontaktpersonLeverantors.Add(new KontaktpersonLeverantor
                    {
                        Leverantorsnummer = id,
                        Radnummer = newRadnummer.Value,
                        Fornamn = newFornamn,
                        Efternamn = newEfternamn,
                        TelefonDirekt = newTelefonDirekt,
                        TelefonHem = newTelefonHem,
                        TelefonMobil = newTelefonMobil
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LeverantorExists(leverantor.Leverantorsnummer))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createKontaktperson
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            leverantor.KontaktpersonLeverantors = kontaktpersonLeverantors;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewFornamn"] = newFornamn;
            ViewData["NewEfternamn"] = newEfternamn;
            ViewData["NewTelefonDirekt"] = newTelefonDirekt;
            ViewData["NewTelefonHem"] = newTelefonHem;
            ViewData["NewTelefonMobil"] = newTelefonMobil;
            PopulateEditViewData(leverantor);
            return View(leverantor);
        }

        private void ValidateContactFieldLength(string value, int maximumLength, string modelKey)
        {
            if (value?.Length > maximumLength)
            {
                ModelState.AddModelError(modelKey, $"Värdet får innehålla högst {maximumLength} tecken.");
            }
        }

        private void PopulateEditViewData(Leverantor leverantor)
        {
            ViewData["Land"] = new SelectList(_context.Landskod, "Kod", "Kod", leverantor.Land);
        }

        // GET: Leverantors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leverantor = await _context.Leverantor
                .Include(l => l.LandNavigation)
                .FirstOrDefaultAsync(m => m.Leverantorsnummer == id);
            if (leverantor == null)
            {
                return NotFound();
            }

            return View(leverantor);
        }

        // POST: Leverantors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leverantor = await _context.Leverantor.FindAsync(id);
            _context.Leverantor.Remove(leverantor);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LeverantorExists(int id)
        {
            return _context.Leverantor.Any(e => e.Leverantorsnummer == id);
        }
    }
}
