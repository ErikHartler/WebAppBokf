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
    public sealed class KontoesControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task Index_ReturnsAccountsWithTaxCodeNavigation()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49",
                OmDebet = true
            });
            var controller = new KontoesController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Index());
            var konton = Assert.IsAssignableFrom<IEnumerable<Konto>>(result.Model).ToList();

            var konto = Assert.Single(konton);
            Assert.NotNull(konto.SkattekodNavigation);
            Assert.Equal("Skatteskulder", konto.SkattekodNavigation.Benamning);
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenAccountDoesNotExist()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details("9999"));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
        }

        [Fact]
        public async Task Details_ReturnsMatchingAccount()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49"
            });
            var controller = new KontoesController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Details("1930"));

            var konto = Assert.IsType<Konto>(result.Model);
            Assert.Equal("Bank", konto.Benamning);
            Assert.NotNull(konto.SkattekodNavigation);
        }

        [Fact]
        public void Create_ReturnsViewWithTaxCodeOptions()
        {
            var controller = new KontoesController(Context);

            var result = Assert.IsType<ViewResult>(controller.Create());

            var options = Assert.IsType<SelectList>(result.ViewData["Skattekod"]);
            Assert.Equal(12, options.Count());
        }

        [Fact]
        public async Task Create_PersistsNewAccountAndRedirectsToIndex()
        {
            var controller = new KontoesController(Context);

            var result = await controller.Create(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49",
                OmDebet = true
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(KontoesController.Index), redirect.ActionName);
            var saved = await Context.Konto.SingleAsync(
                konto => konto.Kontonummer == "1930",
                TestContext.Current.CancellationToken);
            Assert.Equal("2.49", saved.Skattekod);
        }

        [Fact]
        public async Task Create_AllowsMissingTaxCode()
        {
            var controller = new KontoesController(Context);

            var result = await controller.Create(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank"
            });

            Assert.IsType<RedirectToActionResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsViewAndModelErrorForUnknownTaxCode()
        {
            var controller = new KontoesController(Context);

            var result = await controller.Create(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "9.99"
            });

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Konto.Skattekod), controller.ModelState.Keys);
            Assert.False(await Context.Konto.AnyAsync(
                konto => konto.Kontonummer == "1930",
                TestContext.Current.CancellationToken));
            Assert.NotNull(viewResult.ViewData["Skattekod"]);
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenAccountDoesNotExist()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit("9999"));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit(null));
        }

        [Fact]
        public async Task EditGet_ReturnsMatchingAccountWithTaxCodeOptions()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49"
            });
            var controller = new KontoesController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Edit("1930"));

            Assert.IsType<Konto>(result.Model);
            Assert.IsType<SelectList>(result.ViewData["Skattekod"]);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenRouteKeyDoesNotMatchModelKey()
        {
            var controller = new KontoesController(Context);

            var result = await controller.Edit("9999", new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank"
            });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenAccountNoLongerExists()
        {
            var controller = new KontoesController(Context);

            var result = await controller.Edit("9998", new Konto
            {
                Kontonummer = "9998",
                Benamning = "Saknas"
            });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorForUnknownTaxCode()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49"
            });
            Context.ChangeTracker.Clear();
            var controller = new KontoesController(Context);

            var result = await controller.Edit("1930", new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "9.99"
            });

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Konto.Skattekod), controller.ModelState.Keys);
            Assert.NotNull(viewResult.ViewData["Skattekod"]);
            var saved = await Context.Konto.AsNoTracking().SingleAsync(
                konto => konto.Kontonummer == "1930",
                TestContext.Current.CancellationToken);
            Assert.Equal("2.49", saved.Skattekod);
        }

        [Fact]
        public async Task EditPost_UpdatesAccountAndRedirectsToIndex()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49",
                IbDebetKr = 10m
            });
            Context.ChangeTracker.Clear();
            var controller = new KontoesController(Context);

            var result = await controller.Edit("1930", new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank och kassa",
                Skattekod = "3.27",
                IbDebetKr = 20m
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(KontoesController.Index), redirect.ActionName);
            var saved = await Context.Konto.AsNoTracking().SingleAsync(
                konto => konto.Kontonummer == "1930",
                TestContext.Current.CancellationToken);
            Assert.Equal("Bank och kassa", saved.Benamning);
            Assert.Equal("3.27", saved.Skattekod);
            Assert.Equal(20m, saved.IbDebetKr);
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenAccountDoesNotExist()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete("9999"));
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new KontoesController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete(null));
        }

        [Fact]
        public async Task DeleteGet_ReturnsMatchingAccount()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49"
            });
            var controller = new KontoesController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Delete("1930"));

            Assert.IsType<Konto>(result.Model);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesAccountAndRedirectsToIndex()
        {
            await AddKontoAsync(new Konto
            {
                Kontonummer = "1930",
                Benamning = "Bank",
                Skattekod = "2.49"
            });
            var controller = new KontoesController(Context);

            var result = await controller.DeleteConfirmed("1930");

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(KontoesController.Index), redirect.ActionName);
            Assert.False(await Context.Konto.AnyAsync(
                konto => konto.Kontonummer == "1930",
                TestContext.Current.CancellationToken));
        }

        private async Task AddKontoAsync(Konto konto)
        {
            Context.Konto.Add(konto);
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
    }
}
