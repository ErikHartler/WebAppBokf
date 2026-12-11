using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppCRUD.ViewModels;

namespace WebAppCRUD.Controllers
{
    public class MomsperiodersController(BokforingContext context) : AbstractController(context)
    {
        public async Task<IActionResult> Index()
        {
            var periods = _context.Momsperioder
                .Include(period => period.VerifikationsnrNavigation)
                .OrderBy(period => period.MomsperiodStart)
                .ThenBy(period => period.Id);
            return View(await periods.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder
                .Include(item => item.VerifikationsnrNavigation)
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            if (period == null)
            {
                return NotFound();
            }

            var report = new MomsperioderReportViewModel { Period = period };
            if (period.MomsperiodStart.HasValue && period.MomsperiodSlut.HasValue &&
                period.MomsperiodSlut.Value.Date >= period.MomsperiodStart.Value.Date)
            {
                report.Accounts = await GetAccountReportRows(
                    period.MomsperiodStart.Value.Date,
                    period.MomsperiodSlut.Value.Date);
                if (!HasAllReportAccounts(report.Accounts))
                {
                    return NotFound("Ett eller flera konton som rapporten kräver hittades inte.");
                }
            }

            return View(report);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateVerifikationOptions();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MomsperiodStart,MomsperiodSlut,SenasteInbetDatum,Verifikationsnr")] Momsperioder period)
        {
            await ValidatePeriod(period);
            if (ModelState.IsValid)
            {
                _context.Add(period);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateVerifikationOptions(period.Verifikationsnr);
            return View(period);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder.FindAsync(id.Value);
            if (period == null)
            {
                return NotFound();
            }

            await PopulateVerifikationOptions(period.Verifikationsnr);
            return View(period);
        }

        public async Task<IActionResult> Report(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            if (period == null)
            {
                return NotFound();
            }

            if (!period.MomsperiodStart.HasValue || !period.MomsperiodSlut.HasValue)
            {
                return BadRequest("Momsperioden måste ha både start- och slutdatum för att skapa rapporten.");
            }

            var startDate = period.MomsperiodStart.Value.Date;
            var endDate = period.MomsperiodSlut.Value.Date;
            if (endDate < startDate)
            {
                return BadRequest("Momsperiodens slutdatum kan inte vara före startdatumet.");
            }

            var accounts = await GetAccountReportRows(startDate, endDate);
            string[] missingAccounts = ReportAccountNumbers.Except(accounts.Select(account => account.Kontonummer)).ToArray();
            if (missingAccounts.Length > 0)
            {
                return NotFound($"Följande konton hittades inte: {string.Join(", ", missingAccounts)}.");
            }

            return View(new MomsperioderReportViewModel
            {
                Period = period,
                Accounts = accounts
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,MomsperiodStart,MomsperiodSlut,SenasteInbetDatum,Verifikationsnr")] Momsperioder period)
        {
            if (id != period.Id)
            {
                return NotFound();
            }

            var existingPeriod = await _context.Momsperioder.FindAsync(id);
            if (existingPeriod == null)
            {
                return NotFound();
            }

            await ValidatePeriod(period, id);
            if (!ModelState.IsValid)
            {
                await PopulateVerifikationOptions(period.Verifikationsnr);
                return View(period);
            }

            existingPeriod.MomsperiodStart = period.MomsperiodStart;
            existingPeriod.MomsperiodSlut = period.MomsperiodSlut;
            existingPeriod.SenasteInbetDatum = period.SenasteInbetDatum;
            existingPeriod.Verifikationsnr = period.Verifikationsnr;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            var period = await _context.Momsperioder
                .Include(item => item.VerifikationsnrNavigation)
                .FirstOrDefaultAsync(item => item.Id == id.Value);
            if (period == null)
            {
                return NotFound();
            }

            return View(period);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var period = await _context.Momsperioder.FindAsync(id);
            if (period == null)
            {
                return NotFound();
            }

            _context.Momsperioder.Remove(period);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private static readonly string[] ReportAccountNumbers = { "3001", "3004", "2611", "2641" };

        private async Task<List<MomsperioderAccountReportRow>> GetAccountReportRows(DateTime startDate, DateTime endDate)
        {
            var endExclusive = endDate.AddDays(1);
            var accounts = await _context.Konto.AsNoTracking()
                .Where(konto => ReportAccountNumbers.Contains(konto.Kontonummer))
                .Select(konto => new MomsperioderAccountReportRow
                {
                    Kontonummer = konto.Kontonummer,
                    Benamning = konto.Benamning,
                    Summa = (konto.Kontonummer == "3001" || konto.Kontonummer == "3004" ? -1m : 1m) *
                        (_context.Transaktion
                            .Where(transaktion => transaktion.Konto == konto.Kontonummer &&
                                transaktion.VerifikationNavigation.Transaktionsdatum >= startDate &&
                                transaktion.VerifikationNavigation.Transaktionsdatum < endExclusive)
                            .Sum(transaktion => (decimal?)((transaktion.DebetKr ?? 0m) - (transaktion.KreditKr ?? 0m))) ?? 0m)
                })
                .ToListAsync();
            return accounts
                .OrderBy(account => Array.IndexOf(ReportAccountNumbers, account.Kontonummer))
                .ToList();
        }

        private static bool HasAllReportAccounts(IEnumerable<MomsperioderAccountReportRow> accounts)
        {
            var accountNumbers = accounts.Select(account => account.Kontonummer).ToHashSet();
            return ReportAccountNumbers.All(accountNumbers.Contains);
        }

        private async Task ValidatePeriod(Momsperioder period, int? currentId = null)
        {
            if (await _context.Momsperioder.AnyAsync(item =>
                    item.Id != currentId && item.MomsperiodStart == period.MomsperiodStart))
            {
                ModelState.AddModelError(nameof(period.MomsperiodStart), "Det finns redan en momsperiod med detta startdatum.");
            }

            if (period.Verifikationsnr.HasValue &&
                !await _context.Verifikation.AnyAsync(item => item.Verifikationsnummer == period.Verifikationsnr.Value))
            {
                ModelState.AddModelError(nameof(period.Verifikationsnr), "Välj en giltig verifikation.");
            }
        }

        private async Task PopulateVerifikationOptions(int? selectedVerifikationsnr = null)
        {
            ViewData[nameof(Momsperioder.Verifikationsnr)] = new SelectList(
                await _context.Verifikation.OrderBy(item => item.Verifikationsnummer).ToListAsync(),
                nameof(Verifikation.Verifikationsnummer),
                nameof(Verifikation.Verifikationsnummer),
                selectedVerifikationsnr);
        }
    }
}
