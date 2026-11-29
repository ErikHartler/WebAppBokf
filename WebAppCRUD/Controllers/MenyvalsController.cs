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
    public class MenyvalsController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Menyvals
        public async Task<IActionResult> Index()
        {
            return View(await _context.Menyval.ToListAsync());
        }

        // GET: Menyvals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menyval = await _context.Menyval
                .FirstOrDefaultAsync(m => m.Menyvalsnr == id);
            if (menyval == null)
            {
                return NotFound();
            }

            return View(menyval);
        }

        // GET: Menyvals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Menyvals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Menyvalsnr,Menyval1,Meny,Beskrivning,Form,Report,Query,ShellFunction")] Menyval menyval)
        {
            if (ModelState.IsValid)
            {
                _context.Add(menyval);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(menyval);
        }

        // GET: Menyvals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menyval = await _context.Menyval
                .Include(m => m.MenyvalPeople)
                .Include(m => m.MenyvalPersFunkts)
                .FirstOrDefaultAsync(m => m.Menyvalsnr == id);
            if (menyval == null)
            {
                return NotFound();
            }
            PopulateEditViewData(menyval);
            return View(menyval);
        }

        // POST: Menyvals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Menyvalsnr,Menyval1,Meny,Beskrivning,Form,Report,Query,ShellFunction")] Menyval menyval,
            [Bind("Id,Anvandare,AnvandAntal,AnvandSenast,MakeCmd")] List<MenyvalPerson> menyvalPeople,
            bool createMenyvalPerson = false,
            string newAnvandare = null,
            int? newAnvandAntal = null,
            System.DateTime? newAnvandSenast = null,
            bool newMakeCmd = false,
            [Bind("Id,Personalfunktion")] List<MenyvalPersFunkt> menyvalPersFunkts = null,
            bool createMenyvalPersFunkt = false,
            string newPersonalfunktion = null)
        {
            if (id != menyval.Menyvalsnr)
            {
                return NotFound();
            }

            var existingMenyval = await _context.Menyval
                .Include(m => m.MenyvalPeople)
                .Include(m => m.MenyvalPersFunkts)
                .FirstOrDefaultAsync(m => m.Menyvalsnr == id);
            if (existingMenyval == null)
            {
                return NotFound();
            }

            menyvalPeople ??= new List<MenyvalPerson>();
            var existingPeople = existingMenyval.MenyvalPeople.ToDictionary(m => m.Id);
            if (menyvalPeople.Count != existingPeople.Count ||
                menyvalPeople.Select(m => m.Id).Distinct().Count() != menyvalPeople.Count ||
                menyvalPeople.Any(m => !existingPeople.ContainsKey(m.Id)))
            {
                return BadRequest();
            }

            menyvalPersFunkts ??= new List<MenyvalPersFunkt>();
            var existingFunctions = existingMenyval.MenyvalPersFunkts.ToDictionary(m => m.Id);
            if (menyvalPersFunkts.Count != existingFunctions.Count ||
                menyvalPersFunkts.Select(m => m.Id).Distinct().Count() != menyvalPersFunkts.Count ||
                menyvalPersFunkts.Any(m => !existingFunctions.ContainsKey(m.Id)))
            {
                return BadRequest();
            }

            var assignedFunctions = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var (submittedFunction, index) in menyvalPersFunkts.Select((function, index) => (function, index)))
            {
                if (string.IsNullOrWhiteSpace(submittedFunction.Personalfunktion) ||
                    submittedFunction.Personalfunktion.Length > 20 ||
                    !await _context.Personalfunktion.AnyAsync(p => p.Funktion == submittedFunction.Personalfunktion))
                {
                    ModelState.AddModelError($"MenyvalPersFunkts[{index}].Personalfunktion", "Välj en giltig personalfunktion.");
                }
                else if (!assignedFunctions.Add(submittedFunction.Personalfunktion))
                {
                    ModelState.AddModelError($"MenyvalPersFunkts[{index}].Personalfunktion", "Funktionen är redan tilldelad detta menyval.");
                }
            }

            if (createMenyvalPersFunkt)
            {
                if (string.IsNullOrWhiteSpace(newPersonalfunktion) ||
                    newPersonalfunktion.Length > 20 ||
                    !await _context.Personalfunktion.AnyAsync(p => p.Funktion == newPersonalfunktion))
                {
                    ModelState.AddModelError("newPersonalfunktion", "Välj en giltig personalfunktion.");
                }
                else if (!assignedFunctions.Add(newPersonalfunktion))
                {
                    ModelState.AddModelError("newPersonalfunktion", "Funktionen är redan tilldelad detta menyval.");
                }
            }

            var assignedUsers = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            foreach (var (submittedPerson, index) in menyvalPeople.Select((person, index) => (person, index)))
            {
                if (string.IsNullOrWhiteSpace(submittedPerson.Anvandare) ||
                    submittedPerson.Anvandare.Length > 10 ||
                    !await _context.Personal.AnyAsync(p => p.Signatur == submittedPerson.Anvandare))
                {
                    ModelState.AddModelError($"MenyvalPeople[{index}].Anvandare", "Välj en giltig användare.");
                }
                else if (!assignedUsers.Add(submittedPerson.Anvandare))
                {
                    ModelState.AddModelError($"MenyvalPeople[{index}].Anvandare", "Användaren är redan tilldelad detta menyval.");
                }
            }

            if (createMenyvalPerson)
            {
                if (string.IsNullOrWhiteSpace(newAnvandare) ||
                    newAnvandare.Length > 10 ||
                    !await _context.Personal.AnyAsync(p => p.Signatur == newAnvandare))
                {
                    ModelState.AddModelError("newAnvandare", "Välj en giltig användare.");
                }
                else if (!assignedUsers.Add(newAnvandare))
                {
                    ModelState.AddModelError("newAnvandare", "Användaren är redan tilldelad detta menyval.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingMenyval).CurrentValues.SetValues(menyval);

                foreach (var submittedPerson in menyvalPeople)
                {
                    var existingPerson = existingPeople[submittedPerson.Id];
                    existingPerson.Anvandare = submittedPerson.Anvandare;
                    existingPerson.AnvandAntal = submittedPerson.AnvandAntal;
                    existingPerson.AnvandSenast = submittedPerson.AnvandSenast;
                    existingPerson.MakeCmd = submittedPerson.MakeCmd;
                    existingPerson.Menyvalsnummer = id;
                }

                if (createMenyvalPerson)
                {
                    existingMenyval.MenyvalPeople.Add(new MenyvalPerson
                    {
                        Menyvalsnummer = id,
                        Anvandare = newAnvandare,
                        AnvandAntal = newAnvandAntal,
                        AnvandSenast = newAnvandSenast,
                        MakeCmd = newMakeCmd
                    });
                }

                foreach (var submittedFunction in menyvalPersFunkts)
                {
                    var existingFunction = existingFunctions[submittedFunction.Id];
                    existingFunction.Personalfunktion = submittedFunction.Personalfunktion;
                    existingFunction.Menyvalsnummer = id;
                }

                if (createMenyvalPersFunkt)
                {
                    existingMenyval.MenyvalPersFunkts.Add(new MenyvalPersFunkt
                    {
                        Menyvalsnummer = id,
                        Personalfunktion = newPersonalfunktion
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenyvalExists(menyval.Menyvalsnr))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createMenyvalPerson || createMenyvalPersFunkt
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            menyval.MenyvalPeople = menyvalPeople;
            menyval.MenyvalPersFunkts = menyvalPersFunkts;
            ViewData["NewPersonalfunktion"] = newPersonalfunktion;
            ViewData["NewAnvandare"] = newAnvandare;
            ViewData["NewAnvandAntal"] = newAnvandAntal;
            ViewData["NewAnvandSenast"] = newAnvandSenast;
            ViewData["NewMakeCmd"] = newMakeCmd;
            PopulateEditViewData(menyval);
            return View(menyval);
        }

        private void PopulateEditViewData(Menyval menyval)
        {
            ViewData["AnvandareOptions"] = new SelectList(
                _context.Personal.OrderBy(p => p.Signatur), "Signatur", "Signatur");
            ViewData["PersonalfunktionOptions"] = new SelectList(
                _context.Personalfunktion.OrderBy(p => p.Funktion), "Funktion", "Funktion");
        }

        // GET: Menyvals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var menyval = await _context.Menyval
                .FirstOrDefaultAsync(m => m.Menyvalsnr == id);
            if (menyval == null)
            {
                return NotFound();
            }

            return View(menyval);
        }

        // POST: Menyvals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var menyval = await _context.Menyval.FindAsync(id);
            _context.Menyval.Remove(menyval);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MenyvalExists(int id)
        {
            return _context.Menyval.Any(e => e.Menyvalsnr == id);
        }
    }
}
