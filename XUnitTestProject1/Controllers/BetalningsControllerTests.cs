using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebAppCRUD.Controllers;
using Xunit;
using XUnitTestProject1.MemoryBasedTests;

namespace XUnitTestProject1.Controllers
{
    [Trait("Type", "Db")]
    public sealed class BetalningsControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task Index_ReturnsPaymentsOrderedByTransactionDate()
        {
            await SeedReferencesAsync();
            Context.Betalning.AddRange(
                new Betalning { Betalsatt = "BG", Kundnr = 1, Transdatum = new DateTime(2026, 1, 1) },
                new Betalning { Betalsatt = "BG", Kundnr = 1, Transdatum = new DateTime(2026, 2, 1) });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Index());
            var payments = Assert.IsAssignableFrom<IEnumerable<Betalning>>(result.Model).ToList();

            Assert.Equal(2, payments.Count);
            Assert.Equal(new DateTime(2026, 2, 1), payments[0].Transdatum);
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenPaymentDoesNotExist()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(999));
        }

        [Fact]
        public async Task Details_ReturnsMatchingPaymentWithRelations()
        {
            await SeedReferencesAsync();
            var payment = new Betalning
            {
                Betalsatt = "BG",
                Kundnr = 1,
                Kundfakturanr = 700,
                Transdatum = new DateTime(2026, 1, 1)
            };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Details(payment.Id));

            var model = Assert.IsType<Betalning>(result.Model);
            Assert.NotNull(model.BetalsattNavigation);
            Assert.NotNull(model.KundnrNavigation);
            Assert.NotNull(model.KundfakturanrNavigation);
        }

        [Fact]
        public async Task Create_ReturnsViewWithAllOptions()
        {
            var controller = new BetalningsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Create());

            Assert.IsType<SelectList>(result.ViewData[nameof(Betalning.Betalsatt)]);
            Assert.IsType<SelectList>(result.ViewData[nameof(Betalning.Kundnr)]);
            Assert.IsType<SelectList>(result.ViewData[nameof(Betalning.Kundfakturanr)]);
            Assert.IsType<SelectList>(result.ViewData[nameof(Betalning.Leverantorsnr)]);
            Assert.IsType<SelectList>(result.ViewData[nameof(Betalning.Levfakturanr)]);
        }

        [Fact]
        public async Task Create_PersistsPaymentAndRedirectsToIndex()
        {
            await SeedReferencesAsync();
            var controller = new BetalningsController(Context);

            var result = await controller.Create(new Betalning
            {
                Betalsatt = "BG",
                Kundnr = 1,
                Kundfakturanr = 700,
                Leverantorsnr = 1,
                Levfakturanr = 800,
                Inbetalning = 100m,
                Transdatum = new DateTime(2026, 1, 1)
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(BetalningsController.Index), redirect.ActionName);
            var saved = await Context.Betalning.SingleAsync(TestContext.Current.CancellationToken);
            Assert.Equal("BG", saved.Betalsatt);
            Assert.Equal(100m, saved.Inbetalning);
        }

        [Fact]
        public async Task Create_ReturnsViewAndModelErrorsForInvalidReferences()
        {
            var controller = new BetalningsController(Context);

            var result = await controller.Create(new Betalning
            {
                Betalsatt = "SAKNAS",
                Kundnr = 999,
                Kundfakturanr = 999,
                Leverantorsnr = 999,
                Levfakturanr = 999
            });

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Betalning.Betalsatt), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Kundnr), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Kundfakturanr), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Leverantorsnr), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Levfakturanr), controller.ModelState.Keys);
            Assert.NotNull(viewResult.ViewData[nameof(Betalning.Betalsatt)]);
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(null));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenPaymentDoesNotExist()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(999));
        }

        [Fact]
        public async Task EditGet_ReturnsMatchingPaymentWithOptions()
        {
            await SeedReferencesAsync();
            var payment = new Betalning { Betalsatt = "BG", Kundnr = 1 };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Edit(payment.Id));

            Assert.IsType<Betalning>(result.Model);
            Assert.NotNull(result.ViewData[nameof(Betalning.Betalsatt)]);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenIdDoesNotMatchModel()
        {
            var controller = new BetalningsController(Context);

            var result = await controller.Edit(1, new Betalning { Id = 2, Betalsatt = "BG", Kundnr = 1 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenPaymentDoesNotExist()
        {
            var controller = new BetalningsController(Context);

            var result = await controller.Edit(999, new Betalning { Id = 999, Betalsatt = "BG", Kundnr = 1 });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorsForInvalidReferences()
        {
            await SeedReferencesAsync();
            var payment = new Betalning { Betalsatt = "BG", Kundnr = 1 };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = await controller.Edit(payment.Id, new Betalning
            {
                Id = payment.Id,
                Betalsatt = "SAKNAS",
                Kundnr = 999,
                Kundfakturanr = 999
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Betalning.Betalsatt), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Kundnr), controller.ModelState.Keys);
            Assert.Contains(nameof(Betalning.Kundfakturanr), controller.ModelState.Keys);
        }

        [Fact]
        public async Task EditPost_UpdatesPaymentAndRedirectsToIndex()
        {
            await SeedReferencesAsync();
            var payment = new Betalning { Betalsatt = "BG", Kundnr = 1, Inbetalning = 50m };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = await controller.Edit(payment.Id, new Betalning
            {
                Id = payment.Id,
                Betalsatt = "BG",
                Kundnr = 1,
                Inbetalning = 75m,
                Transdatum = new DateTime(2026, 3, 1)
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(BetalningsController.Index), redirect.ActionName);
            var saved = await Context.Betalning.AsNoTracking().SingleAsync(
                item => item.Id == payment.Id,
                TestContext.Current.CancellationToken);
            Assert.Equal(75m, saved.Inbetalning);
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(null));
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenPaymentDoesNotExist()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(999));
        }

        [Fact]
        public async Task DeleteGet_ReturnsMatchingPayment()
        {
            await SeedReferencesAsync();
            var payment = new Betalning { Betalsatt = "BG", Kundnr = 1 };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Delete(payment.Id));

            Assert.IsType<Betalning>(result.Model);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesPaymentAndRedirectsToIndex()
        {
            await SeedReferencesAsync();
            var payment = new Betalning { Betalsatt = "BG", Kundnr = 1 };
            Context.Betalning.Add(payment);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new BetalningsController(Context);

            var result = await controller.DeleteConfirmed(payment.Id);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(BetalningsController.Index), redirect.ActionName);
            Assert.False(await Context.Betalning.AnyAsync(
                item => item.Id == payment.Id,
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task DeleteConfirmed_ReturnsNotFoundForMissingPayment()
        {
            var controller = new BetalningsController(Context);

            Assert.IsType<NotFoundResult>(await controller.DeleteConfirmed(999));
        }

        private async Task SeedReferencesAsync()
        {
            Context.Betalsatt.Add(new Betalsatt { Kod = "BG", Beskrivning = "Bankgiro" });
            Context.Kund.Add(new Kund { Kundnummer = 1, Kundnamn = "Kund" });
            Context.Faktura.Add(new Faktura
            {
                Fakturanummer = 700,
                Kundnamn = "Kund",
                Fakturadatum = new DateTime(2026, 1, 1)
            });
            Context.Leverantor.Add(new Leverantor { Leverantorsnummer = 1, Namn = "Leverantör" });
            Context.LevFaktura.Add(new LevFaktura { LevFakturanummer = 800 });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
    }
}
