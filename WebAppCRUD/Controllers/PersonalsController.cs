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
    public class PersonalsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Personals
        public async Task<IActionResult> Index()
        {
            return View(await _context.Personal.ToListAsync());
        }

        // GET: Personals/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personal = await _context.Personal
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Signatur == id);
            if (personal == null)
            {
                return NotFound();
            }

            return View(personal);
        }

        // GET: Personals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Signatur,Fornamn,Efternamn,Telefonnummer,Mobiltelefon,Personalfunktion,IntroViaknappar")] Personal personal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(personal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(personal);
        }

        // GET: Personals/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personal = await _context.Personal
                .Include(p => p.MenyvalPeople)
                .FirstOrDefaultAsync(p => p.Signatur == id);
            if (personal == null)
            {
                return NotFound();
            }
            PopulateEditViewData();
            return View(personal);
        }

        // POST: Personals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("Signatur,Fornamn,Efternamn,Telefonnummer,Mobiltelefon,Personalfunktion,IntroViaknappar")] Personal personal,
            [Bind("Id,Menyvalsnummer,AnvandAntal,AnvandSenast,MakeCmd")] List<MenyvalPerson> menyvalPeople,
            bool createMenyvalPerson = false,
            int? newMenyvalsnummer = null,
            int? newAnvandAntal = null,
            System.DateTime? newAnvandSenast = null,
            bool newMakeCmd = false)
        {
            if (id != personal.Signatur)
            {
                return NotFound();
            }

            var existingPersonal = await _context.Personal
                .Include(p => p.MenyvalPeople)
                .FirstOrDefaultAsync(p => p.Signatur == id);
            if (existingPersonal == null)
            {
                return NotFound();
            }

            menyvalPeople ??= [];
            var existingRows = existingPersonal.MenyvalPeople.ToDictionary(m => m.Id);
            if (menyvalPeople.Count != existingRows.Count ||
                menyvalPeople.Select(m => m.Id).Distinct().Count() != menyvalPeople.Count ||
                menyvalPeople.Any(m => !existingRows.ContainsKey(m.Id)))
            {
                return BadRequest();
            }

            var assignedMenuIds = new HashSet<int>();
            foreach (var (submittedPerson, index) in menyvalPeople.Select((person, index) => (person, index)))
            {
                if (!await _context.Menyval.AnyAsync(m => m.Menyvalsnr == submittedPerson.Menyvalsnummer))
                {
                    ModelState.AddModelError($"MenyvalPeople[{index}].Menyvalsnummer", "Välj ett giltigt menyval.");
                }
                if (!assignedMenuIds.Add(submittedPerson.Menyvalsnummer))
                {
                    ModelState.AddModelError($"MenyvalPeople[{index}].Menyvalsnummer", "Menyvalet är redan tilldelat denna användare.");
                }
            }

            if (createMenyvalPerson)
            {
                if (!newMenyvalsnummer.HasValue ||
                    !await _context.Menyval.AnyAsync(m => m.Menyvalsnr == newMenyvalsnummer.Value))
                {
                    ModelState.AddModelError("newMenyvalsnummer", "Välj ett giltigt menyval.");
                }
                else if (!assignedMenuIds.Add(newMenyvalsnummer.Value))
                {
                    ModelState.AddModelError("newMenyvalsnummer", "Menyvalet är redan tilldelat denna användare.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingPersonal).CurrentValues.SetValues(personal);

                foreach (var submittedPerson in menyvalPeople)
                {
                    var existingPerson = existingRows[submittedPerson.Id];
                    existingPerson.Menyvalsnummer = submittedPerson.Menyvalsnummer;
                    existingPerson.AnvandAntal = submittedPerson.AnvandAntal;
                    existingPerson.AnvandSenast = submittedPerson.AnvandSenast;
                    existingPerson.MakeCmd = submittedPerson.MakeCmd;
                    existingPerson.Anvandare = id;
                }

                if (createMenyvalPerson)
                {
                    existingPersonal.MenyvalPeople.Add(new MenyvalPerson
                    {
                        Anvandare = id,
                        Menyvalsnummer = newMenyvalsnummer.Value,
                        AnvandAntal = newAnvandAntal,
                        AnvandSenast = newAnvandSenast,
                        MakeCmd = newMakeCmd
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PersonalExists(personal.Signatur))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createMenyvalPerson
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            personal.MenyvalPeople = menyvalPeople;
            ViewData["NewMenyvalsnummer"] = newMenyvalsnummer;
            ViewData["NewAnvandAntal"] = newAnvandAntal;
            ViewData["NewAnvandSenast"] = newAnvandSenast;
            ViewData["NewMakeCmd"] = newMakeCmd;
            PopulateEditViewData();
            return View(personal);
        }

        private void PopulateEditViewData()
        {
            ViewData["MenyvalOptions"] = new SelectList(
                _context.Menyval.OrderBy(m => m.Menyvalsnr), "Menyvalsnr", "Menyvalsnr");
        }

        // GET: Personals/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personal = await _context.Personal
                .FirstOrDefaultAsync(m => m.Signatur == id);
            if (personal == null)
            {
                return NotFound();
            }

            return View(personal);
        }

        // POST: Personals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var personal = await _context.Personal.FindAsync(id);
            _context.Personal.Remove(personal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PersonalExists(string id)
        {
            return _context.Personal.Any(e => e.Signatur == id);
        }
    }
}
