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

       

        private static HomeController CreateController(
            )
        {
#nullable enable
            var settings = new Dictionary<string, string?>();
#nullable restore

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
