using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFData;
using EfLibrary.EFModels;
namespace WebAppCRUD.Controllers
{
    public class MeniesController(BokforingContext context) : AbstractController(context)
    {
        //private readonly BokforingContext _context;


        // GET: Menies
        public async Task<IActionResult> Index()
        {
            return View(await _context.Meny.ToListAsync());
        }

        // GET: Menies/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meny = await _context.Meny
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Kod == id);
            if (meny == null)
            {
                return NotFound();
            }

            return View(meny);
        }

        // GET: Menies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Menies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Meny1,Beskrivning,Presentationsordning")] Meny meny)
        {
            if (ModelState.IsValid)
            {
                _context.Add(meny);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(meny);
        }

        // GET: Menies/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meny = await _context.Meny
                .Include(m => m.Menyvals)
                .FirstOrDefaultAsync(m => m.Kod == id);
            if (meny == null)
            {
                return NotFound();
            }
            return View(meny);
        }

        // POST: Menies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            [Bind("Kod,Beskrivning,Presentationsordning")] Meny meny,
            [Bind("Menyvalsnr,Kod,Beskrivning,Form,Report,Query,ShellFunction")] List<Menyval> menyvals,
            bool createMenyval = false,
            int? newMenyvalsnr = null,
            string newKod = null,
            string newBeskrivning = null,
            string newForm = null,
            string newReport = null,
            string newQuery = null,
            string newShellFunction = null)
        {
            if (id != meny.Kod)
            {
                return NotFound();
            }

            var existingMeny = await _context.Meny
                .Include(m => m.Menyvals)
                .FirstOrDefaultAsync(m => m.Kod == id);
            if (existingMeny == null)
            {
                return NotFound();
            }

            menyvals ??= [];
            var existingRows = existingMeny.Menyvals.ToDictionary(m => m.Menyvalsnr);
            if (menyvals.Count != existingRows.Count ||
                menyvals.Select(m => m.Menyvalsnr).Distinct().Count() != menyvals.Count ||
                menyvals.Any(m => !existingRows.ContainsKey(m.Menyvalsnr)))
            {
                return BadRequest();
            }

            foreach (var (submittedMenyval, index) in menyvals.Select((menyval, index) => (menyval, index)))
            {
                ValidateMenyvalFields(submittedMenyval, $"Menyvals[{index}]");
            }

            if (createMenyval)
            {
                if (!newMenyvalsnr.HasValue || await _context.Menyval.AnyAsync(m => m.Menyvalsnr == newMenyvalsnr.Value))
                {
                    ModelState.AddModelError("newMenyvalsnr", "Ange ett unikt menyvalsnummer.");
                }
                ValidateMenyvalFields(new Menyval
                {
                    Kod = newKod,
                    Beskrivning = newBeskrivning,
                    Form = newForm,
                    Report = newReport,
                    Query = newQuery,
                    ShellFunction = newShellFunction
                }, "new");
            }

            if (ModelState.IsValid)
            {
                _context.Entry(existingMeny).CurrentValues.SetValues(meny);

                foreach (var submittedMenyval in menyvals)
                {
                    var existingMenyval = existingRows[submittedMenyval.Menyvalsnr];
                    existingMenyval.Kod = submittedMenyval.Kod;
                    existingMenyval.Beskrivning = submittedMenyval.Beskrivning;
                    existingMenyval.Form = submittedMenyval.Form;
                    existingMenyval.Report = submittedMenyval.Report;
                    existingMenyval.Query = submittedMenyval.Query;
                    existingMenyval.ShellFunction = submittedMenyval.ShellFunction;
                    existingMenyval.Meny = id;
                }

                if (createMenyval)
                {
                    existingMeny.Menyvals.Add(new Menyval
                    {
                        Menyvalsnr = newMenyvalsnr.Value,
                        Kod = newKod,
                        Meny = id,
                        Beskrivning = newBeskrivning,
                        Form = newForm,
                        Report = newReport,
                        Query = newQuery,
                        ShellFunction = newShellFunction
                    });
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MenyExists(meny.Kod))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return createMenyval
                    ? RedirectToAction(nameof(Edit), new { id })
                    : RedirectToAction(nameof(Index));
            }

            meny.Menyvals = menyvals;
            ViewData["NewMenyvalsnr"] = newMenyvalsnr;
            ViewData["NewKod"] = newKod;
            ViewData["NewBeskrivning"] = newBeskrivning;
            ViewData["NewForm"] = newForm;
            ViewData["NewReport"] = newReport;
            ViewData["NewQuery"] = newQuery;
            ViewData["NewShellFunction"] = newShellFunction;
            return View(meny);
        }

        private void ValidateMenyvalFields(Menyval menyval, string prefix)
        {
            string FieldName(string propertyName) => prefix == "new" ? $"new{propertyName}" : $"{prefix}.{propertyName}";

            if (menyval.Kod?.Length > 20)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.Kod)), "Menyval får vara högst 20 tecken.");
            }
            if (menyval.Beskrivning?.Length > 100)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.Beskrivning)), "Beskrivningen får vara högst 100 tecken.");
            }
            if (menyval.Form?.Length > 50)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.Form)), "Formulär får vara högst 50 tecken.");
            }
            if (menyval.Report?.Length > 50)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.Report)), "Rapport får vara högst 50 tecken.");
            }
            if (menyval.Query?.Length > 50)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.Query)), "Fråga får vara högst 50 tecken.");
            }
            if (menyval.ShellFunction?.Length > 50)
            {
                ModelState.AddModelError(FieldName(nameof(menyval.ShellFunction)), "Shell-funktion får vara högst 50 tecken.");
            }
        }

        // GET: Menies/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meny = await _context.Meny
                .FirstOrDefaultAsync(m => m.Kod == id);
            if (meny == null)
            {
                return NotFound();
            }

            return View(meny);
        }

        // POST: Menies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var meny = await _context.Meny.FindAsync(id);
            _context.Meny.Remove(meny);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MenyExists(string id)
        {
            return _context.Meny.Any(e => e.Kod == id);
        }
    }
}
