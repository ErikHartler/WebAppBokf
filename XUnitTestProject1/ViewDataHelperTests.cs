using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppCRUD;
using Xunit;

namespace XUnitTestProject1
{
    public sealed class ViewDataHelperTests : SqliteBokforingTestBase
    {
        [Fact]
        public async Task PopulateFakturanr_ReturnsPlaceholderAndInvoicesInDescendingOrder()
        {
            Context.Faktura.AddRange(
                new Faktura { Fakturanummer = 101, Kundnamn = "Alpha", BeloppInklMomsKr = 125.5m },
                new Faktura { Fakturanummer = 102, Kundnamn = "Zulu", BeloppInklMomsKr = null });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var items = new ViewDataHelper(Context).PopulateFakturanr(101).ToList();

            Assert.Equal(3, items.Count);
            Assert.Equal("-- Välj --", items[0].Text);
            Assert.Equal(string.Empty, items[0].Value);
            Assert.Equal(new[] { string.Empty, "102", "101" }, items.Select(item => item.Value));
            Assert.Equal("102 - Zulu - ", items[1].Text);
            Assert.StartsWith("101 - Alpha - ", items[2].Text, StringComparison.Ordinal);
            Assert.True(items[2].Selected);
            Assert.False(items[1].Selected);
        }

        [Fact]
        public async Task PopulateKundnr_ReturnsPlaceholderAndCustomersOrderedByName()
        {
            Context.Kund.AddRange(
                new Kund { Kundnummer = 2, Kundnamn = "Zulu" },
                new Kund { Kundnummer = 1, Kundnamn = "Alpha" });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var items = new ViewDataHelper(Context).PopulateKundnr(2).ToList();

            Assert.Equal(3, items.Count);
            Assert.Equal("-- Välj --", items[0].Text);
            Assert.Equal(new[] { string.Empty, "1", "2" }, items.Select(item => item.Value));
            Assert.Equal("1 - Alpha", items[1].Text);
            Assert.Equal("2 - Zulu", items[2].Text);
            Assert.True(items[2].Selected);
            Assert.False(items[1].Selected);
        }

        [Fact]
        public async Task PopulateKontonr_ReturnsPlaceholderAndAccountsOrderedByNumber()
        {
            Context.Konto.AddRange(
                new Konto { Kontonummer = "3001", Benamning = "Försäljning" },
                new Konto { Kontonummer = "1930", Benamning = "Bank" });
            await Context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var items = new ViewDataHelper(Context).PopulateKontonr().ToList();

            Assert.Equal(3, items.Count);
            Assert.Equal("-- Välj --", items[0].Text);
            Assert.Equal(new[] { string.Empty, "1930", "3001" }, items.Select(item => item.Value));
            Assert.Equal("1930 - Bank", items[1].Text);
            Assert.Equal("3001 - Försäljning", items[2].Text);
            Assert.DoesNotContain(items, item => item.Selected);
        }

        [Fact]
        public void PopulateFakturanr_ReturnsOnlyPlaceholderWhenThereAreNoInvoices()
        {
            var items = new ViewDataHelper(Context).PopulateFakturanr(null).ToList();

            var item = Assert.Single(items);
            Assert.Equal("-- Välj --", item.Text);
            Assert.Equal(string.Empty, item.Value);
            Assert.False(item.Selected);
        }

        [Fact]
        public void PopulateKundnr_ReturnsOnlyPlaceholderWhenThereAreNoCustomers()
        {
            var items = new ViewDataHelper(Context).PopulateKundnr(null).ToList();

            Assert.Single(items);
        }

        [Fact]
        public void PopulateKontonr_ReturnsOnlyPlaceholderWhenThereAreNoAccounts()
        {
            var items = new ViewDataHelper(Context).PopulateKontonr().ToList();

            Assert.Single(items);
        }
    }
}
