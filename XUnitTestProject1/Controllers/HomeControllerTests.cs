using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using WebAppCRUD.Controllers;
using WebAppCRUD.Models;
using Xunit;

namespace XUnitTestProject1.Controllers
{
    [Trait("Type", "Controller")]
    public sealed class HomeControllerTests
    {
        [Fact]
        public void Index_ReturnsView()
        {
            var controller = CreateController();

            Assert.IsType<ViewResult>(controller.Index());
        }

        [Fact]
        public void Privacy_ReturnsView()
        {
            var controller = CreateController();

            Assert.IsType<ViewResult>(controller.Privacy());
        }

        [Fact]
        public void Settings_PassesConfiguredAccessDatabasePathToTheView()
        {
            var controller = CreateController(@"C:\data\books.mdb");

            var result = Assert.IsType<ViewResult>(controller.Settings());

            Assert.Equal(@"C:\data\books.mdb", result.ViewData["AccessDatabasePath"]);
        }

        [Fact]
        public void Settings_UsesEmptyStringWhenNoPathIsConfigured()
        {
            var controller = CreateController(accessDatabasePath: null);

            var result = Assert.IsType<ViewResult>(controller.Settings());

            Assert.Equal(string.Empty, result.ViewData["AccessDatabasePath"]);
        }

        [Fact]
        public void Error_ReturnsViewModelWithRequestId()
        {
            var controller = CreateController();
            var httpContext = new DefaultHttpContext { TraceIdentifier = "trace-123" };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            var previousActivity = Activity.Current;
            Activity.Current = null;
            try
            {
                var result = Assert.IsType<ViewResult>(controller.Error());

                var model = Assert.IsType<ErrorViewModel>(result.Model);
                Assert.Equal("trace-123", model.RequestId);
            }
            finally
            {
                Activity.Current = previousActivity;
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("relative.mdb")]
        public async Task RunAccessImport_RedirectsWithErrorForInvalidPath(string accessDatabasePath)
        {
            var controller = CreateController();

            var result = await controller.RunAccessImport(accessDatabasePath);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(HomeController.Settings), redirect.ActionName);
            Assert.NotNull(controller.TempData["SettingsProcessError"]);
        }

        [Fact]
        public async Task RunAccessImport_RedirectsWithErrorWhenTheFileDoesNotExist()
        {
            var controller = CreateController();
            string missingFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".mdb");

            var result = await controller.RunAccessImport(missingFile);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(HomeController.Settings), redirect.ActionName);
            Assert.NotNull(controller.TempData["SettingsProcessError"]);
        }

        [Fact]
        public async Task RunAccessImport_RedirectsWithErrorWhenSsisCannotStart()
        {
            string accessFile = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".mdb");
            await File.WriteAllTextAsync(accessFile, string.Empty, TestContext.Current.CancellationToken);
            try
            {
                var controller = CreateController(
                    accessDatabasePath: accessFile,
                    dtexecPath: Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".exe"));

                var result = await controller.RunAccessImport(accessFile);

                var redirect = Assert.IsType<RedirectToActionResult>(result);
                Assert.Equal(nameof(HomeController.Settings), redirect.ActionName);
                Assert.Equal(
                    "SSIS kunde inte startas. Kontrollera att dtexec.exe är installerat och tillgängligt.",
                    controller.TempData["SettingsProcessError"]);
            }
            finally
            {
                File.Delete(accessFile);
            }
        }

        private static HomeController CreateController(
            string accessDatabasePath = null,
            string dtexecPath = null)
        {
#nullable enable
            var settings = new Dictionary<string, string?>();
#nullable restore
            if (accessDatabasePath != null)
            {
                settings["Ssis:AccessDatabasePath"] = accessDatabasePath;
            }

            if (dtexecPath != null)
            {
                settings["Ssis:DtexecPath"] = dtexecPath;
            }

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            return new HomeController(NullLogger<HomeController>.Instance, configuration)
            {
                TempData = new TempDataDictionary(new DefaultHttpContext(), new NullTempDataProvider())
            };
        }

        private sealed class NullTempDataProvider : ITempDataProvider
        {
            public IDictionary<string, object> LoadTempData(HttpContext context)
            {
                return new Dictionary<string, object>();
            }

            public void SaveTempData(HttpContext context, IDictionary<string, object> values)
            {
            }
        }
    }
}
