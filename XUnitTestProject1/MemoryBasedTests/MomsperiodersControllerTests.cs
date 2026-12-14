using System;
using System.Threading.Tasks;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppCRUD.Controllers;
using WebAppCRUD.ViewModels;
using Xunit;

namespace XUnitTestProject1.MemoryBasedTests
{
    [Trait("Type", "Controller")]
    public sealed class MomsperiodersControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task Index_ReturnsPeriodsOrderedByStartDate()
        {
            Context.Momsperioder.AddRange(
                new Momsperioder { MomsperiodStart = new DateTime(2026, 2, 1), MomsperiodSlut = new DateTime(2026, 2, 28) },
                new Momsperioder { MomsperiodStart = new DateTime(2026, 1, 1), MomsperiodSlut = new DateTime(2026, 1, 31) });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Index());
            var periods = Assert.IsAssignableFrom<System.Collections.Generic.IEnumerable<Momsperioder>>(result.Model);

            Assert.Equal(
                new DateTime?[] { new DateTime(2026, 1, 1), new DateTime(2026, 2, 1) },
                System.Linq.Enumerable.Select(periods, period => period.MomsperiodStart));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenPeriodDoesNotExist()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(999));
        }

        [Fact]
        public async Task Details_ReturnsReportWithoutAccountsWhenDatesAreMissing()
        {
            var period = new Momsperioder();
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Details(period.Id));

            var report = Assert.IsType<MomsperioderReportViewModel>(result.Model);
            Assert.Empty(report.Accounts);
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenRequiredAccountsAreMissing()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = await controller.Details(period.Id);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsViewWithVerificationOptions()
        {
            var controller = new MomsperiodersController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Create());

            Assert.IsType<SelectList>(result.ViewData[nameof(Momsperioder.Verifikationsnr)]);
        }

        [Fact]
        public async Task Create_PersistsPeriodAndRedirectsToIndex()
        {
            var controller = new MomsperiodersController(Context);

            var result = await controller.Create(new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 3, 31)
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(MomsperiodersController.Index), redirect.ActionName);
            Assert.True(await Context.Momsperioder.AnyAsync(
                period => period.MomsperiodStart == new DateTime(2026, 1, 1),
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task Create_ReturnsViewAndModelErrorForDuplicateStartDate()
        {
            Context.Momsperioder.Add(new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = await controller.Create(new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 3, 31)
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Momsperioder.MomsperiodStart), controller.ModelState.Keys);
        }

        [Fact]
        public async Task Create_ReturnsViewAndModelErrorForUnknownVerification()
        {
            var controller = new MomsperiodersController(Context);

            var result = await controller.Create(new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 2, 1),
                MomsperiodSlut = new DateTime(2026, 2, 28),
                Verifikationsnr = 999
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Momsperioder.Verifikationsnr), controller.ModelState.Keys);
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(null));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenPeriodDoesNotExist()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(999));
        }

        [Fact]
        public async Task EditGet_ReturnsMatchingPeriodWithVerificationOptions()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Edit(period.Id));

            Assert.IsType<Momsperioder>(result.Model);
            Assert.IsType<SelectList>(result.ViewData[nameof(Momsperioder.Verifikationsnr)]);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenIdDoesNotMatchModel()
        {
            var controller = new MomsperiodersController(Context);

            var result = await controller.Edit(1, new Momsperioder { Id = 2 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenPeriodDoesNotExist()
        {
            var controller = new MomsperiodersController(Context);

            var result = await controller.Edit(999, new Momsperioder { Id = 999 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorForDuplicateStartDate()
        {
            var first = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            var second = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 2, 1),
                MomsperiodSlut = new DateTime(2026, 2, 28)
            };
            Context.Momsperioder.AddRange(first, second);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = await controller.Edit(second.Id, new Momsperioder
            {
                Id = second.Id,
                MomsperiodStart = first.MomsperiodStart,
                MomsperiodSlut = second.MomsperiodSlut
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Momsperioder.MomsperiodStart), controller.ModelState.Keys);
        }

        [Fact]
        public async Task EditPost_UpdatesPeriodAndRedirectsToIndex()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = await controller.Edit(period.Id, new Momsperioder
            {
                Id = period.Id,
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 2, 28),
                SenasteInbetDatum = new DateTime(2026, 3, 12)
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(MomsperiodersController.Index), redirect.ActionName);
            var saved = await Context.Momsperioder.AsNoTracking().SingleAsync(
                item => item.Id == period.Id,
                TestContext.Current.CancellationToken);
            Assert.Equal(new DateTime(2026, 2, 28), saved.MomsperiodSlut);
            Assert.Equal(new DateTime(2026, 3, 12), saved.SenasteInbetDatum);
        }

        [Fact]
        public async Task Report_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Report(null));
        }

        [Fact]
        public async Task Report_ReturnsNotFoundWhenPeriodDoesNotExist()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Report(999));
        }

        [Fact]
        public async Task Report_ReturnsBadRequestWhenDatesAreMissing()
        {
            var period = new Momsperioder();
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            Assert.IsType<BadRequestObjectResult>(await controller.Report(period.Id));
        }

        [Fact]
        public async Task Report_ReturnsBadRequestWhenEndDateIsBeforeStartDate()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 2, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            Assert.IsType<BadRequestObjectResult>(await controller.Report(period.Id));
        }

        [Fact]
        public async Task Report_ReturnsNotFoundWhenRequiredAccountsAreMissing()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundObjectResult>(await controller.Report(period.Id));
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(null));
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenPeriodDoesNotExist()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(999));
        }

        [Fact]
        public async Task DeleteGet_ReturnsMatchingPeriod()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Delete(period.Id));

            Assert.IsType<Momsperioder>(result.Model);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesPeriodAndRedirectsToIndex()
        {
            var period = new Momsperioder
            {
                MomsperiodStart = new DateTime(2026, 1, 1),
                MomsperiodSlut = new DateTime(2026, 1, 31)
            };
            Context.Momsperioder.Add(period);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new MomsperiodersController(Context);

            var result = await controller.DeleteConfirmed(period.Id);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(MomsperiodersController.Index), redirect.ActionName);
            Assert.False(await Context.Momsperioder.AnyAsync(
                item => item.Id == period.Id,
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task DeleteConfirmed_ReturnsNotFoundForMissingPeriod()
        {
            var controller = new MomsperiodersController(Context);

            Assert.IsType<NotFoundResult>(await controller.DeleteConfirmed(999));
        }
    }
}
