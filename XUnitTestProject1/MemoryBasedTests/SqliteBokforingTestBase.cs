using System.Threading.Tasks;
using EFData;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace XUnitTestProject1.MemoryBasedTests
{
    /// <summary>
    /// Base class for unit tests that need a real (but isolated) relational database.
    /// Every test gets its own in-memory SQLite database with the EF model and seed data.
    /// </summary>
    [Trait("SqliteMode", "Memory")]
    public abstract class SqliteBokforingTestBase : IAsyncLifetime
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        protected BokforingContext Context { get; private set; } = null!;

        public async ValueTask InitializeAsync()
        {
            await _connection.OpenAsync(TestContext.Current.CancellationToken);
            var options = new DbContextOptionsBuilder<BokforingContext>()
                .UseSqlite(_connection)
                .Options;
            Context = new BokforingContext(options);
            await Context.Database.EnsureCreatedAsync(TestContext.Current.CancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
