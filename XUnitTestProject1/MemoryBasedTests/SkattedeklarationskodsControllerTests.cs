using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppCRUD.Controllers;
using Xunit;

namespace XUnitTestProject1.MemoryBasedTests
{
    [Trait("Type", "Controller")]
    public sealed class SkattedeklarationskodsControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task Index_ReturnsAllCodesOrderedByCode()
        {
            Context.Skattedeklarationskod.Add(new Skattedeklarationskod
            {
                Kod = "9.99",
                Benamning = "Egen kod",
                FaltKod = "9999"
            });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);
            var controller = new SkattedeklarationskodsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Index());
            var codes = Assert.IsAssignableFrom<IEnumerable<Skattedeklarationskod>>(result.Model).ToList();

            Assert.Equal(13, codes.Count);
            Assert.Equal(codes.OrderBy(code => code.Kod).Select(code => code.Kod), codes.Select(code => code.Kod));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenCodeDoesNotExist()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details("9.99"));
        }

        [Fact]
        public async Task Details_ReturnsNotFoundWhenIdIsMissing()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Details(null));
        }

        [Fact]
        public async Task Details_ReturnsMatchingCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Details("2.49"));

            var code = Assert.IsType<Skattedeklarationskod>(result.Model);
            Assert.Equal("Skatteskulder", code.Benamning);
            Assert.Equal("7368", code.FaltKod);
        }

        [Fact]
        public void Create_ReturnsView()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<ViewResult>(controller.Create());
        }

        [Fact]
        public async Task Create_PersistsNewCodeAndRedirectsToIndex()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Create(new Skattedeklarationskod
            {
                Kod = "9.98",
                Benamning = "Ny kod",
                FaltKod = "9998"
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(SkattedeklarationskodsController.Index), redirect.ActionName);
            var saved = await Context.Skattedeklarationskod.SingleAsync(
                code => code.Kod == "9.98",
                TestContext.Current.CancellationToken);
            Assert.Equal("Ny kod", saved.Benamning);
        }

        [Fact]
        public async Task Create_ReturnsViewAndModelErrorWhenNameIsAlreadyUsed()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Create(new Skattedeklarationskod
            {
                Kod = "9.97",
                Benamning = "Skatteskulder",
                FaltKod = "9997"
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Skattedeklarationskod.Benamning), controller.ModelState.Keys);
            Assert.False(await Context.Skattedeklarationskod.AnyAsync(
                code => code.Kod == "9.97",
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task EditGet_ReturnsNotFoundWhenCodeDoesNotExist()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Edit("9.99"));
        }

        [Fact]
        public async Task EditGet_ReturnsMatchingCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Edit("2.49"));

            var code = Assert.IsType<Skattedeklarationskod>(result.Model);
            Assert.Equal("Skatteskulder", code.Benamning);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenRouteKeyDoesNotMatchModelKey()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Edit("2.49", new Skattedeklarationskod
            {
                Kod = "2.26",
                Benamning = "Kassa, bank och redovisningsmedel",
                FaltKod = "7281"
            });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsNotFoundWhenCodeDoesNotExist()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Edit("9.99", new Skattedeklarationskod
            {
                Kod = "9.99",
                Benamning = "Ny kod",
                FaltKod = "9999"
            });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditPost_ReturnsViewAndModelErrorWhenNameBelongsToAnotherCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Edit("2.49", new Skattedeklarationskod
            {
                Kod = "2.49",
                Benamning = "Kundfordringar",
                FaltKod = "7368"
            });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Skattedeklarationskod.Benamning), controller.ModelState.Keys);
            var saved = await Context.Skattedeklarationskod.FindAsync(
                ["2.49", TestContext.Current.CancellationToken],
                TestContext.Current.CancellationToken);
            Assert.Equal("Skatteskulder", saved!.Benamning);
        }

        [Fact]
        public async Task EditPost_UpdatesNameWithoutChangingCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.Edit("2.49", new Skattedeklarationskod
            {
                Kod = "2.49",
                Benamning = "Skatteskulder ändrad",
                FaltKod = "7368"
            });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(SkattedeklarationskodsController.Index), redirect.ActionName);
            var saved = await Context.Skattedeklarationskod.FindAsync(
                ["2.49", TestContext.Current.CancellationToken],
                TestContext.Current.CancellationToken);
            Assert.Equal("2.49", saved!.Kod);
            Assert.Equal("Skatteskulder ändrad", saved.Benamning);
        }

        [Fact]
        public async Task DeleteGet_ReturnsNotFoundWhenCodeDoesNotExist()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<NotFoundResult>(await controller.Delete("9.99"));
        }

        [Fact]
        public async Task DeleteGet_ReturnsMatchingCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = Assert.IsType<ViewResult>(await controller.Delete("2.49"));

            Assert.IsType<Skattedeklarationskod>(result.Model);
        }

        [Fact]
        public async Task DeleteConfirmed_RemovesCodeAndRedirectsToIndex()
        {
            var controller = new SkattedeklarationskodsController(Context);

            var result = await controller.DeleteConfirmed("2.49");

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(SkattedeklarationskodsController.Index), redirect.ActionName);
            Assert.False(await Context.Skattedeklarationskod.AnyAsync(
                code => code.Kod == "2.49",
                TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task DeleteConfirmed_ReturnsNotFoundForMissingCode()
        {
            var controller = new SkattedeklarationskodsController(Context);

            Assert.IsType<NotFoundResult>(await controller.DeleteConfirmed("9.99"));
        }
    }
}
