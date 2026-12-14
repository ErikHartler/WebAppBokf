using System.Linq;
using System.Threading.Tasks;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WebAppCRUD.Controllers;
using Xunit;

namespace XUnitTestProject1.MemoryBasedTests
{
    [Trait("Type", "Controller")]
    public sealed class ValutasControllerTests : IAsyncLifetime
    {
        private readonly SqliteConnection _connection = new("Data Source=valuta-controller-tests;Mode=Memory;Cache=Shared");
        private BokforingContext _context = null!;
        private ValutasController _controller = null!;

        public async ValueTask InitializeAsync()
        {
            await _connection.OpenAsync(TestContext.Current.CancellationToken);
            var options = new DbContextOptionsBuilder<BokforingContext>()
                .UseSqlite(_connection)
                .Options;
            _context = new BokforingContext(options);
            await _context.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);
            _controller = new ValutasController(_context);
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
            await _connection.DisposeAsync();
        }

        [Fact]
        public async Task IndexReturnsCurrenciesInCodeOrder()
        {
            _context.Valuta.AddRange(
                new Valuta { Kod = "ZZZ", Benamning = "Last" },
                new Valuta { Kod = "AAA", Benamning = "First" });
            await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var result = Assert.IsType<ViewResult>(await _controller.Index());
            var currencies = Assert.IsType<System.Collections.Generic.IEnumerable<Valuta>>(result.Model, exactMatch: false);

            Assert.Equal(["AAA", "EUR", "SEK", "ZZZ"], currencies.Select(currency => currency.Kod));
        }

        [Fact]
        public async Task DetailsReturnsNotFoundWhenCurrencyDoesNotExist()
        {
            var result = await _controller.Details("XXX");

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DetailsReturnsMatchingCurrency()
        {
            var result = Assert.IsType<ViewResult>(await _controller.Details("EUR"));

            var currency = Assert.IsType<Valuta>(result.Model);
            Assert.Equal("Euros", currency.Benamning);
        }

        [Fact]
        public async Task CreatePersistsNewCurrencyAndRedirectsToIndex()
        {
            var result = await _controller.Create(new Valuta { Kod = "NOK", Benamning = "Norwegian kroner" });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(ValutasController.Index), redirect.ActionName);
            var savedCurrency = await _context.Valuta.SingleAsync(currency => currency.Kod == "NOK", TestContext.Current.CancellationToken);
            Assert.Equal("Norwegian kroner", savedCurrency.Benamning);
        }

        [Fact]
        public async Task CreateReturnsViewAndModelErrorWhenNameIsAlreadyUsed()
        {
            _context.Valuta.Add(new Valuta { Kod = "NOK", Benamning = "Norwegian kroner" });
            await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var result = await _controller.Create(new Valuta { Kod = "DKK", Benamning = "Norwegian kroner" });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Valuta.Benamning), _controller.ModelState.Keys);
            Assert.False(await _context.Valuta.AnyAsync(currency => currency.Kod == "DKK", TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task EditReturnsNotFoundWhenRouteKeyDoesNotMatchModelKey()
        {
            var result = await _controller.Edit("EUR", new Valuta { Kod = "SEK", Benamning = "Changed" });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task EditReturnsViewAndModelErrorWhenNameBelongsToAnotherCurrency()
        {
            var result = await _controller.Edit("EUR", new Valuta { Kod = "EUR", Benamning = "Svenska kronor" });

            Assert.IsType<ViewResult>(result);
            Assert.Contains(nameof(Valuta.Benamning), _controller.ModelState.Keys);
            Assert.Equal("Euros", (await _context.Valuta.FindAsync(["EUR", TestContext.Current.CancellationToken], TestContext.Current.CancellationToken))!.Benamning);
        }

        [Fact]
        public async Task EditUpdatesNameWithoutChangingCurrencyKey()
        {
            var result = await _controller.Edit("EUR", new Valuta { Kod = "EUR", Benamning = "Euro" });

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(ValutasController.Index), redirect.ActionName);
            var savedCurrency = await _context.Valuta.FindAsync(["EUR", TestContext.Current.CancellationToken], TestContext.Current.CancellationToken);
            Assert.Equal("EUR", savedCurrency!.Kod);
            Assert.Equal("Euro", savedCurrency.Benamning);
        }

        [Fact]
        public async Task DeleteConfirmedRemovesCurrencyAndRedirectsToIndex()
        {
            var result = await _controller.DeleteConfirmed("EUR");

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(ValutasController.Index), redirect.ActionName);
            Assert.False(await _context.Valuta.AnyAsync(currency => currency.Kod == "EUR", TestContext.Current.CancellationToken));
        }

        [Fact]
        public async Task DeleteConfirmedReturnsNotFoundForMissingCurrency()
        {
            var result = await _controller.DeleteConfirmed("XXX");

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
