using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;
namespace WebAppCRUD.Controllers
{
    public class KundsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Kunds
        public async Task<IActionResult> Index()
        {
            return View(await _context.Kund.ToListAsync());
        }

        // GET: Kunds/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kund = await _context.Kund
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Kundnummer == id);
            if (kund == null)
            {
                return NotFound();
            }

            return View(kund);
        }

        // GET: Kunds/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Kunds/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Kundnummer,Kundnamn,Box,Postnummer,Ort,KontPersFornamn,KontPersEfternamn,Forfallodagar,Telefon,Telefax,Kommentar,Villkor,Ibkredit,Landskod")] Kund kund)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kund);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kund);
        }

        // GET: Kunds/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kund = await _context.Kund
                .Include(k => k.KontaktpersonKunds)
                .FirstOrDefaultAsync(k => k.Kundnummer == id);
            if (kund == null)
            {
                return NotFound();
            }
            return View(kund);
        }

        // POST: Kunds/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Kundnummer,Kundnamn,Box,Postnummer,Ort,KontPersFornamn,KontPersEfternamn,Forfallodagar,Telefon,Telefax,Kommentar,Villkor,Ibkredit,Landskod")] Kund kund,
            [Bind("Id,Radnummer,Fornamn,Efternamn,TelefonDirekt,TelefonHem,TelefonMobil")] List<KontaktpersonKund> kontaktpersonKunds,
            bool createKontaktperson = false,
            int? newRadnummer = null,
            string newFornamn = null,
            string newEfternamn = null,
            string newTelefonDirekt = null,
            string newTelefonHem = null,
            string newTelefonMobil = null)
        {
            if (id != kund.Kundnummer)
            {
                return NotFound();
            }

            var existingKund = await _context.Kund
                .Include(k => k.KontaktpersonKunds)
                .FirstOrDefaultAsync(k => k.Kundnummer == id);
            if (existingKund == null)
            {
                return NotFound();
            }

            kontaktpersonKunds ??= [];
            var existingContacts = existingKund.KontaktpersonKunds.ToDictionary(k => k.Id);
            if (kontaktpersonKunds.Count != existingContacts.Count ||
                kontaktpersonKunds.Select(k => k.Id).Distinct().Count() != kontaktpersonKunds.Count ||
                kontaktpersonKunds.Any(k => !existingContacts.ContainsKey(k.Id)))
            {
                return BadRequest();
            }

            var rowNumbers = new HashSet<int>();
            foreach (var (submittedContact, index) in kontaktpersonKunds.Select((contact, index) => (contact, index)))
            {
                if (!submittedContact.Radnummer.HasValue || submittedContact.Radnummer <= 0 || !rowNumbers.Add(submittedContact.Radnummer.Value))
                {
                    ModelState.AddModelError($"KontaktpersonKunds[{index}].Radnummer", "Ange ett unikt radnummer större än noll.");
                }
                ValidateContactFieldLength(submittedContact.Fornamn, 30, $"KontaktpersonKunds[{index}].Fornamn", ModelState);
                ValidateContactFieldLength(submittedContact.Efternamn, 30, $"KontaktpersonKunds[{index}].Efternamn", ModelState);
                ValidateContactFieldLength(submittedContact.TelefonDirekt, 255, $"KontaktpersonKunds[{index}].TelefonDirekt", ModelState);
                ValidateContactFieldLength(submittedContact.TelefonHem, 255, $"KontaktpersonKunds[{index}].TelefonHem", ModelState);
                ValidateContactFieldLength(submittedContact.TelefonMobil, 255, $"KontaktpersonKunds[{index}].TelefonMobil", ModelState);
            }

            if (createKontaktperson)
            {
                if (!newRadnummer.HasValue || newRadnummer <= 0 || !rowNumbers.Add(newRadnummer.Value))
                {
                    ModelState.AddModelError("newRadnummer", "Ange ett unikt radnummer större än noll.");
                }
                ValidateContactFieldLength(newFornamn, 30, "newFornamn", ModelState);
                ValidateContactFieldLength(newEfternamn, 30, "newEfternamn", ModelState);
                ValidateContactFieldLength(newTelefonDirekt, 255, "newTelefonDirekt", ModelState);
                ValidateContactFieldLength(newTelefonHem, 255, "newTelefonHem", ModelState);
                ValidateContactFieldLength(newTelefonMobil, 255, "newTelefonMobil", ModelState);
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingKund).CurrentValues.SetValues(kund);

                foreach (var submittedContact in kontaktpersonKunds)
                {
                    var existingContact = existingContacts[submittedContact.Id];
                    existingContact.Radnummer = submittedContact.Radnummer;
                    existingContact.Fornamn = submittedContact.Fornamn;
                    existingContact.Efternamn = submittedContact.Efternamn;
                    existingContact.TelefonDirekt = submittedContact.TelefonDirekt;
                    existingContact.TelefonHem = submittedContact.TelefonHem;
                    existingContact.TelefonMobil = submittedContact.TelefonMobil;
                    existingContact.Kundnummer = id;
                }

                if (createKontaktperson)
                {
                    existingKund.KontaktpersonKunds.Add(new KontaktpersonKund
                    {
                        Kundnummer = id,
                        Radnummer = newRadnummer,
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
                    if (!KundExists(kund.Kundnummer))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createKontaktperson
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            kund.KontaktpersonKunds = kontaktpersonKunds;
            ViewData["NewRadnummer"] = newRadnummer;
            ViewData["NewFornamn"] = newFornamn;
            ViewData["NewEfternamn"] = newEfternamn;
            ViewData["NewTelefonDirekt"] = newTelefonDirekt;
            ViewData["NewTelefonHem"] = newTelefonHem;
            ViewData["NewTelefonMobil"] = newTelefonMobil;
            return View(kund);
        }

        private static void ValidateContactFieldLength(string value, int maximumLength, string modelKey, ModelStateDictionary modelState)
        {
            if (value?.Length > maximumLength)
            {
                modelState.AddModelError(modelKey, $"Värdet får innehålla högst {maximumLength} tecken.");
            }
        }

        // GET: Kunds/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kund = await _context.Kund
                .FirstOrDefaultAsync(m => m.Kundnummer == id);
            if (kund == null)
            {
                return NotFound();
            }

            return View(kund);
        }

        // POST: Kunds/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kund = await _context.Kund.FindAsync(id);
            _context.Kund.Remove(kund);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool KundExists(int id)
        {
            return _context.Kund.Any(e => e.Kundnummer == id);
        }
    }
}
