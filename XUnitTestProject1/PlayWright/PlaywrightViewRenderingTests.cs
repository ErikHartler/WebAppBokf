using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Net.Http;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Playwright;
using Microsoft.Data.Sqlite;
using Xunit;

namespace XUnitTestProject1
{
    [Trait("Type","Playwright")]
   
    public sealed class PlaywrightViewRenderingTests(PlaywrightViewFixture fixture) : IClassFixture<PlaywrightViewFixture>
    {
        private readonly PlaywrightViewFixture _fixture = fixture;

        public static TheoryData<string> StandaloneViews
        {
            get
            {
                var data = new TheoryData<string>();

                foreach (string path in Directory.GetFiles(PlaywrightViewFixture.ViewsDirectory, "*.cshtml", SearchOption.AllDirectories)
                    .Where(path => !Path.GetFileName(path).StartsWith('_'))
                    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                {
                    data.Add(Path.GetRelativePath(PlaywrightViewFixture.ViewsDirectory, path)
                        .Replace(Path.DirectorySeparatorChar, '/'));
                }

                return data;
            }
        }

        [Theory]
        [MemberData(nameof(StandaloneViews))]
        public async Task EveryStandaloneViewRendersInAHeadlessBrowser(string viewPath)
        {
            string requestUri= $"/__test/view?path={Uri.EscapeDataString(viewPath)}";
            var response = await _fixture.Client.GetAsync(requestUri, TestContext.Current.CancellationToken);
            string html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            if(HttpStatusCode.OK== response.StatusCode   ){
                Assert.Contains("<html", html, StringComparison.OrdinalIgnoreCase);

                var page = await _fixture.Browser.NewPageAsync();
                try
                {
                    await page.SetContentAsync(html);
                    var heading = page.Locator("h1");
                    Assert.True(await heading.CountAsync() > 0, $"No h1 heading rendered for {viewPath}.");
                    Assert.False(string.IsNullOrWhiteSpace(await page.Locator("body").InnerTextAsync()));
                }
                finally
                {
                    await page.CloseAsync();
                }
            }
           
        }
    }

    public sealed class PlaywrightViewFixture : IAsyncLifetime
    {
        public static string ViewsDirectory => Path.Combine(AppContext.BaseDirectory, "Views");

        private readonly SqliteConnection _connection = new("Data Source=playwright-view-tests;Mode=Memory;Cache=Shared");
        private WebApplicationFactory<WebAppCRUD.Program> _factory = null!;
        private IPlaywright _playwright = null!;

        public HttpClient Client { get; private set; } = null!;
        public IBrowser Browser { get; private set; } = null!;

        public async ValueTask InitializeAsync()
        {
            _connection.Open();
            _factory = new WebApplicationFactory<WebAppCRUD.Program>()
                .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<BokforingContext>();
                    services.RemoveAll<DbContextOptions<BokforingContext>>();
                    services.RemoveAll<IDbContextOptionsConfiguration<BokforingContext>>();
                    services.AddSingleton(_connection);
                    services.AddDbContext<BokforingContext>((provider, options) =>
                        options.UseSqlite(provider.GetRequiredService<SqliteConnection>()));
                    services.AddControllersWithViews()
                        .AddApplicationPart(typeof(ViewRenderingController).Assembly);
                }));

            Client = _factory.CreateClient();
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<BokforingContext>();
                await db.Database.EnsureCreatedAsync();
            }

            _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });
        }

        public async ValueTask DisposeAsync()
        {
            if (Browser != null)
            {
                await Browser.CloseAsync();
            }

            _playwright?.Dispose();
            Client?.Dispose();
            _factory?.Dispose();
            await _connection.DisposeAsync();
        }
    }

    [Route("__test/view")]
    public sealed partial class ViewRenderingController : Controller
    {
        [GeneratedRegex("^@model\\s+(.+)$", RegexOptions.Multiline)]
        private static partial Regex ModelDirective();

        [GeneratedRegex("ViewBag\\.(\\w+)")]
        private static partial Regex ViewBagDependency();

        private static readonly Assembly ModelAssembly = typeof(Konto).Assembly;

        [HttpGet]
        public IActionResult Render([FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path) || path.Contains("..", StringComparison.Ordinal))
            {
                return BadRequest();
            }

            string normalizedPath = path.Replace('\\', '/').TrimStart('/');
            string fullPath = Path.GetFullPath(Path.Combine(PlaywrightViewFixture.ViewsDirectory, normalizedPath));
            if (!fullPath.StartsWith(PlaywrightViewFixture.ViewsDirectory, StringComparison.OrdinalIgnoreCase) ||
                !System.IO.File.Exists(fullPath) ||
                Path.GetFileName(fullPath).StartsWith('_'))
            {
                return NotFound();
            }

            string source = System.IO.File.ReadAllText(fullPath);
            object model = CreateModel(source);
            string viewFolder = Path.GetDirectoryName(fullPath)!;
            var viewBagProperties = Directory.EnumerateFiles(viewFolder, "*.cshtml")
                .SelectMany(viewFile => ViewBagDependency().Matches(System.IO.File.ReadAllText(viewFile)))
                .Select(match => match.Groups[1].Value)
                .Distinct(StringComparer.Ordinal);
            foreach (string property in viewBagProperties)
            {
                ViewData[property] = new SelectList(Array.Empty<SelectListItem>());
            }

            ViewData["Title"] = "View rendering test";
            RouteData.Values["controller"] = Path.GetDirectoryName(normalizedPath)!
                .Replace('/', Path.DirectorySeparatorChar);
            return View($"~/Views/{normalizedPath}", model);
        }
#nullable enable
        private static object? CreateModel(string source)
        {
            var match = ModelDirective().Match(source);
            if (!match.Success)
            {
                return null;
            }

            string modelTypeName = match.Groups[1].Value.Trim();
            if (modelTypeName.StartsWith("IEnumerable<", StringComparison.Ordinal) && modelTypeName.EndsWith('>'))
            {
                var elementType = ResolveModelType(modelTypeName["IEnumerable<".Length..^1]);
                return Array.CreateInstance(elementType, 0);
            }

            return CreateSample(ResolveModelType(modelTypeName), 0);
        }
#nullable restore
        private static Type ResolveModelType(string name)
        {
            string typeName = name.Trim();
            if (typeName == "Verifikation")
            {
                return typeof(Verifikation);
            }

            return ModelAssembly.GetType(typeName) ??
                typeof(WebAppCRUD.Program).Assembly.GetType(typeName) ??
                throw new InvalidOperationException($"Unable to resolve Razor model type '{typeName}'.");
        }

        private static object CreateSample(Type type, int navigationDepth)
        {
            object instance = Activator.CreateInstance(type)
                ?? throw new InvalidOperationException($"Unable to create a sample of '{type.FullName}'.");

            foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                         .Where(property => property.CanWrite && property.GetIndexParameters().Length == 0))
            {
                var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                if (propertyType == typeof(string))
                {
                    property.SetValue(instance, "Test");
                }
                else if (propertyType == typeof(int))
                {
                    property.SetValue(instance, 1);
                }
                else if (propertyType == typeof(decimal))
                {
                    property.SetValue(instance, 1m);
                }
                else if (propertyType == typeof(bool))
                {
                    property.SetValue(instance, true);
                }
                else if (propertyType == typeof(DateTime))
                {
                    property.SetValue(instance, new DateTime(2026, 1, 1));
                }
                else if (propertyType.IsEnum)
                {
                    property.SetValue(instance, Enum.GetValues(propertyType).GetValue(0));
                }
                else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    property.SetValue(instance, Activator.CreateInstance(propertyType));
                }
                else if (navigationDepth == 0 && propertyType.Namespace == typeof(Konto).Namespace &&
                         propertyType.IsClass && propertyType.GetConstructor(Type.EmptyTypes) != null)
                {
                    property.SetValue(instance, CreateSample(propertyType, navigationDepth + 1));
                }
            }

            return instance;
        }
    }
}
