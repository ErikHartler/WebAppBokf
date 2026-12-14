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

namespace XUnitTestProject1.MemoryBasedTests
{
    [Trait("Type", "Controller")]
    public sealed class FakturasControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task Index_ReturnsInvoices()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Index());
            var fakturor = Assert.IsAssignableFrom<IEnumerable<Faktura>>(result.Model).ToList();

            Assert.Single(fakturor);
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenInvoiceDoesNotExist()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(999));
        }

        [Fact]
        public async Task Details_ReturnsMatchingInvoice()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Details(500));

            Assert.IsType<Faktura>(result.Model);
        }

        [Fact]
        public void Create_ReturnsViewWithCustomerOptions()
        {
            var controller = new FakturasController(Context);

            var result = Assert.IsType<ViewResult>(controller.Create());

            Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(result.ViewData["Kundnummer"]);
        }

        [Fact]
        public async Task Create_PersistsInvoiceAndRedirectsToIndex()
        {
            var controller = new FakturasController(Context);

            var result = await controller.Create(new Faktura
            {
                Fakturanummer = 600,
                Kundnamn = "Ny kund",
                Fakturadatum = new DateTime(2026, 1, 1)
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(FakturasController.Index), redirect.ActionName);
            Assert.True(await Context.Faktura.AnyAsync(
                faktura => faktura.Fakturanummer == 600,
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task Create_ReturnsViewWithOptionsWhenModelStateIsInvalid()
        {
            var controller = new FakturasController(Context);
            controller.ModelState.AddModelError("Test", "Fel");

            var result = await controller.Create(new Faktura
            {
                Fakturanummer = 601,
                Kundnummer = 12
            });

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(viewResult.ViewData["Kundnummer"]);
            Assert.False(await Context.Faktura.AnyAsync(
                faktura => faktura.Fakturanummer == 601,
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(null));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenInvoiceDoesNotExist()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(999));
        }

        [Fact]
        public async Task EditGet_ReturnsInvoiceWithEditOptions()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Edit(500));

            var faktura = Assert.IsType<Faktura>(result.Model);
            Assert.Single(faktura.Fakturarads);
            Assert.NotNull(result.ViewData["Kundnummer"]);
            Assert.NotNull(result.ViewData["Land"]);
            Assert.NotNull(result.ViewData["ProjektId"]);
            Assert.NotNull(result.ViewData["EnhetOptions"]);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenIdDoesNotMatchModel()
        {
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500, new Faktura { Fakturanummer = 501 }, []);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenInvoiceDoesNotExist()
        {
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500, new Faktura { Fakturanummer = 500 }, []);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsBadRequestWhenRowsAreMissing()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500, new Faktura { Fakturanummer = 500 }, []);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsBadRequestWhenRowIdsAreDuplicated()
        {
            var faktura = await AddFakturaAsync(500, rowCount: 2);
            int rowId = faktura.Fakturarads.First().Id;
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500, new Faktura { Fakturanummer = 500 },
            [
                new Fakturarad { Id = rowId, Radnummer = 1, ProduktTjanst = "A", Enhet = "Timmar" },
                new Fakturarad { Id = rowId, Radnummer = 2, ProduktTjanst = "B", Enhet = "Timmar" }
            ]);

            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorsForInvalidRows()
        {
            var faktura = await AddFakturaAsync(500);
            int rowId = faktura.Fakturarads.First().Id;
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500, new Faktura { Fakturanummer = 500 },
            [
                new Fakturarad
                {
                    Id = rowId,
                    Radnummer = 0,
                    ProduktTjanst = string.Empty,
                    Enhet = "Saknas"
                }
            ]);

            Assert.IsType<ViewResult>(result);
            Assert.Contains("Fakturarads[0].Radnummer", controller.ModelState.Keys);
            Assert.Contains("Fakturarads[0].ProduktTjanst", controller.ModelState.Keys);
            Assert.Contains("Fakturarads[0].Enhet", controller.ModelState.Keys);
        }

        [Fact]
        public async Task EditPost_UpdatesInvoiceAndRows()
        {
            var faktura = await AddFakturaAsync(500);
            int rowId = faktura.Fakturarads.First().Id;
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500,
                new Faktura
                {
                    Fakturanummer = 500,
                    Kundnamn = "Uppdaterad kund",
                    BeloppInklMomsKr = 250m
                },
                [
                    new Fakturarad
                    {
                        Id = rowId,
                        Radnummer = 2,
                        ProduktTjanst = "Uppdaterad rad",
                        Enhet = "Timmar",
                        Enhetspris = 125m,
                        SummaKr = 250m,
                        Antal = 2
                    }
                ]);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(FakturasController.Index), redirect.ActionName);
            var saved = await Context.Faktura.AsNoTracking()
                .Include(item => item.Fakturarads)
                .SingleAsync(item => item.Fakturanummer == 500, TestContext.Current.CancellationToken);
            Assert.Equal("Uppdaterad kund", saved.Kundnamn);
            Assert.Equal(250m, saved.BeloppInklMomsKr);
            var row = Assert.Single(saved.Fakturarads);
            Assert.Equal(2, row.Radnummer);
            Assert.Equal("Uppdaterad rad", row.ProduktTjanst);
            Assert.Equal(250m, row.SummaKr);
            Assert.Equal(2, row.Antal);
        }

        [Fact]
        public async Task EditPost_CreatesNewRowAndRedirectsBackToEdit()
        {
            var faktura = await AddFakturaAsync(500);
            var existingRow = faktura.Fakturarads.Single();
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500,
                new Faktura { Fakturanummer = 500 },
                [
                    new Fakturarad
                    {
                        Id = existingRow.Id,
                        Radnummer = existingRow.Radnummer,
                        ProduktTjanst = existingRow.ProduktTjanst,
                        Enhet = existingRow.Enhet,
                        Enhetspris = existingRow.Enhetspris,
                        SummaKr = existingRow.SummaKr,
                        Antal = existingRow.Antal
                    }
                ],
                createFakturarad: true,
                newRadnummer: 2,
                newProduktTjanst: "Ny rad",
                newEnhetspris: 50m,
                newEnhet: "Timmar",
                newSummaKr: 100m,
                newAntal: 2);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(FakturasController.Edit), redirect.ActionName);
            Assert.Equal(500, redirect.RouteValues["id"]);
            var saved = await Context.Faktura.AsNoTracking()
                .Include(item => item.Fakturarads)
                .SingleAsync(item => item.Fakturanummer == 500, TestContext.Current.CancellationToken);
            Assert.Equal(2, saved.Fakturarads.Count);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorsForInvalidNewRow()
        {
            var faktura = await AddFakturaAsync(500);
            var existingRow = faktura.Fakturarads.Single();
            var controller = new FakturasController(Context);

            var result = await controller.Edit(500,
                new Faktura { Fakturanummer = 500 },
                [
                    new Fakturarad
                    {
                        Id = existingRow.Id,
                        Radnummer = existingRow.Radnummer,
                        ProduktTjanst = existingRow.ProduktTjanst,
                        Enhet = existingRow.Enhet,
                        Enhetspris = existingRow.Enhetspris,
                        SummaKr = existingRow.SummaKr,
                        Antal = existingRow.Antal
                    }
                ],
                createFakturarad: true,
                newRadnummer: 0,
                newProduktTjanst: string.Empty,
                newEnhetspris: null,
                newEnhet: string.Empty,
                newSummaKr: null,
                newAntal: null);

            Assert.IsType<ViewResult>(result);
            Assert.Contains("newRadnummer", controller.ModelState.Keys);
            Assert.Contains("newProduktTjanst", controller.ModelState.Keys);
            Assert.Contains("newEnhetspris", controller.ModelState.Keys);
            Assert.Contains("newEnhet", controller.ModelState.Keys);
            Assert.Contains("newSummaKr", controller.ModelState.Keys);
            Assert.Contains("newAntal", controller.ModelState.Keys);
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(null));
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenInvoiceDoesNotExist()
        {
            var controller = new FakturasController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(999));
        }

        [Fact]
        public async Task DeleteGet_ReturnsMatchingInvoice()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Delete(500));

            Assert.IsType<Faktura>(result.Model);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesInvoiceAndRedirectsToIndex()
        {
            await AddFakturaAsync(500);
            var controller = new FakturasController(Context);

            var result = await controller.DeleteConfirmed(500);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(FakturasController.Index), redirect.ActionName);
            Assert.False(await Context.Faktura.AnyAsync(
                faktura => faktura.Fakturanummer == 500,
                TestContext.Current.CancellationToken));
        }

        private async Task<Faktura> AddFakturaAsync(int fakturanummer, int rowCount = 1)
        {
            var faktura = new Faktura
            {
                Fakturanummer = fakturanummer,
                Kundnamn = "Kund",
                Fakturadatum = new DateTime(2026, 1, 1)
            };

            for (int row = 1; row <= rowCount; row++)
            {
                faktura.Fakturarads.Add(new Fakturarad
                {
                    Radnummer = row,
                    ProduktTjanst = $"Rad {row}",
                    Enhet = "Timmar",
                    Enhetspris = 100m,
                    SummaKr = 100m,
                    Antal = 1
                });
            }

            Context.Faktura.Add(faktura);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            return faktura;
        }
    }
}
