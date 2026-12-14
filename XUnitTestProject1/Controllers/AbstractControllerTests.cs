using System;
using System.Collections.Generic;
using System.Linq;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using WebAppCRUD.Controllers;
using Xunit;
using XUnitTestProject1.MemoryBasedTests;

namespace XUnitTestProject1.Controllers
{
    [Trait("Type", "Controller")]
    public sealed class AbstractControllerTests : SqliteBokforingTestBase
    {
        [Fact]
        public void OnActionExecuted_PopulatesForeignKeyOptionsWithSelectedValue()
        {
            var controller = new EntityTestController(Context);
            var konto = new Konto { Kontonummer = "1930", Benamning = "Bank", Skattekod = "2.49" };
            var viewResult = CreateViewResult(konto);

            controller.OnActionExecuted(CreateExecutedContext(controller, viewResult, "Details"));

            var options = Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(viewResult.ViewData["Skattekod"]).ToList();
            Assert.Equal(13, options.Count);
            Assert.Equal("-- Välj --", options[0].Text);
            Assert.False(options[0].Selected);

            var selected = Assert.Single(options, option => option.Selected);
            Assert.Equal("2.49", selected.Value);
            Assert.Equal("2.49 - Skatteskulder", selected.Text);

            var optionsByForeignKey = Assert.IsType<Dictionary<string, List<SelectListItem>>>(
                viewResult.ViewData["ForeignKeyOptions"]);
            Assert.Equal(options, optionsByForeignKey["Skattekod"]);
        }

        [Fact]
        public void OnActionExecuted_SelectsPlaceholderWhenForeignKeyValueIsNull()
        {
            var controller = new EntityTestController(Context);
            var viewResult = CreateViewResult(null);

            controller.OnActionExecuted(CreateExecutedContext(controller, viewResult, "Create"));

            var options = Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(viewResult.ViewData["Skattekod"]).ToList();
            Assert.True(options[0].Selected);
            Assert.DoesNotContain(options.Skip(1), option => option.Selected);
        }

        [Fact]
        public void OnActionExecuted_ReturnsEarlyWhenControllerHasNoDatabaseContext()
        {
            var controller = new HomeController(
                NullLogger<HomeController>.Instance,
                new ConfigurationBuilder().Build());
            var viewResult = CreateViewResult(new Konto { Kontonummer = "1930", Skattekod = "2.49" });
            var originalViewData = viewResult.ViewData;

            controller.OnActionExecuted(CreateExecutedContext(controller, viewResult, "Details"));

            Assert.Same(originalViewData, viewResult.ViewData);
            Assert.Empty(viewResult.ViewData);
        }

        [Fact]
        public void OnActionExecuted_ReturnsEarlyWhenResultIsNotAViewResult()
        {
            var controller = new EntityTestController(Context);
            var executedContext = CreateExecutedContext(controller, new NotFoundResult(), "Details");

            controller.OnActionExecuted(executedContext);

            Assert.IsType<NotFoundResult>(executedContext.Result);
        }

        [Fact]
        public void OnActionExecuted_ReturnsEarlyForActionsThatDoNotNeedLookupValues()
        {
            var controller = new EntityTestController(Context);
            var viewResult = CreateViewResult(new Konto { Kontonummer = "1930", Skattekod = "2.49" });

            controller.OnActionExecuted(CreateExecutedContext(controller, viewResult, "Index"));

            Assert.Empty(viewResult.ViewData);
        }

        [Fact]
        public void OnActionExecuted_ReturnsEarlyWhenNoEntityTypeCanBeResolved()
        {
            var controller = new EntityTestController(Context);
            var viewResult = CreateViewResult("not-an-entity");

            controller.OnActionExecuted(CreateExecutedContext(controller, viewResult, "Edit"));

            Assert.Empty(viewResult.ViewData);
        }

        private static ViewResult CreateViewResult(object model)
        {
            var viewResult = new ViewResult
            {
                ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            };
            viewResult.ViewData.Model = model;
            return viewResult;
        }

        private static ActionExecutedContext CreateExecutedContext(
            Controller controller,
            IActionResult result,
            string actionName)
        {
            var descriptor = new ControllerActionDescriptor
            {
                ActionName = actionName,
                ControllerName = controller.GetType().Name
            };
            descriptor.RouteValues["action"] = actionName;
            var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), descriptor);

            return new ActionExecutedContext(
                actionContext,
                Array.Empty<IFilterMetadata>(),
                controller)
            {
                Result = result
            };
        }

        private sealed class EntityTestController(BokforingContext context) : AbstractController(context)
        {
            public IActionResult Create(Konto konto) => View(konto);

            public IActionResult Details(Konto konto) => View(konto);

            public IActionResult Edit(string value) => View(value);
        }
    }
}
