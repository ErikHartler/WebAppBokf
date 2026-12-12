using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using WebAppCRUD;
using Xunit;

namespace XUnitTestProject1
{
    [Trait("Type", "Db")]
    public sealed class InvariantDecimalModelBinderTests
    {
        private const string ModelName = "Belopp";

        [Theory]
        [InlineData("1234.56", "1234.56")]
        [InlineData("1234,56", "1234.56")]
        [InlineData("1 234,56", "1234.56")]
        [InlineData("1.234,56", "1234.56")]
        [InlineData("1,234.56", "1234.56")]
        [InlineData("1\u00A0234,56", "1234.56")]
        [InlineData("1\u202F234,56", "1234.56")]
        [InlineData(" 42 ", "42")]
        [InlineData("-12,5", "-12.5")]
        [InlineData(",5", "0.5")]
        [InlineData("12.", "12")]
        [InlineData("0", "0")]
        public async Task BindModelAsync_ParsesSupportedDecimalFormats(string input, string expected)
        {
            var context = CreateContext(typeof(decimal), input);

            await new InvariantDecimalModelBinder().BindModelAsync(context);

            Assert.True(context.Result.IsModelSet);
            Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), Assert.IsType<decimal>(context.Result.Model));
            Assert.Empty(context.ModelState[ModelName].Errors);
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("1,2,3")]
        [InlineData("1.2.3")]
        [InlineData("12a")]
        public async Task BindModelAsync_AddsModelErrorForInvalidInput(string input)
        {
            var context = CreateContext(typeof(decimal), input);

            await new InvariantDecimalModelBinder().BindModelAsync(context);

            Assert.False(context.Result.IsModelSet);
            Assert.True(context.ModelState.ContainsKey(ModelName));
            Assert.NotEmpty(context.ModelState[ModelName].Errors);
        }

        [Fact]
        public async Task BindModelAsync_ReturnsNullForEmptyNullableValue()
        {
            var context = CreateContext(typeof(decimal?), "   ");

            await new InvariantDecimalModelBinder().BindModelAsync(context);

            Assert.True(context.Result.IsModelSet);
            Assert.Null(context.Result.Model);
            Assert.Empty(context.ModelState[ModelName].Errors);
        }

        [Fact]
        public async Task BindModelAsync_FailsForEmptyNonNullableValue()
        {
            var context = CreateContext(typeof(decimal), string.Empty);

            await new InvariantDecimalModelBinder().BindModelAsync(context);

            Assert.False(context.Result.IsModelSet);
            Assert.Empty(context.ModelState[ModelName].Errors);
        }

        [Fact]
        public async Task BindModelAsync_DoesNothingWhenValueIsMissing()
        {
            var context = CreateContext(typeof(decimal), includeValue: false);

            await new InvariantDecimalModelBinder().BindModelAsync(context);

            Assert.False(context.Result.IsModelSet);
            Assert.Empty(context.ModelState);
        }

        [Fact]
        public async Task BindModelAsync_ThrowsWhenBindingContextIsNull()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => new InvariantDecimalModelBinder().BindModelAsync(null!));
        }

        [Theory]
        [InlineData(typeof(decimal), true)]
        [InlineData(typeof(decimal?), true)]
        [InlineData(typeof(int), false)]
        [InlineData(typeof(double), false)]
        [InlineData(typeof(float), false)]
        [InlineData(typeof(string), false)]
        public void GetBinder_ReturnsBinderOnlyForDecimalTypes(Type modelType, bool expectsBinder)
        {
            var binder = new InvariantDecimalModelBinderProvider()
                .GetBinder(new TestModelBinderProviderContext(modelType));

            Assert.Equal(expectsBinder, binder is InvariantDecimalModelBinder);
        }

        [Fact]
        public void GetBinder_ThrowsWhenContextIsNull()
        {
            var provider = new InvariantDecimalModelBinderProvider();

            Assert.Throws<ArgumentNullException>(() => provider.GetBinder(null!));
        }

        private static DefaultModelBindingContext CreateContext(
            Type modelType,
            string value = "",
            bool includeValue = true)
        {
            var valueProvider = includeValue
                ? new QueryStringValueProvider(
                    BindingSource.Query,
                    new QueryCollection(new Dictionary<string, StringValues>(StringComparer.OrdinalIgnoreCase)
                    {
                        [ModelName] = value
                    }),
                    CultureInfo.InvariantCulture)
                : new QueryStringValueProvider(
                    BindingSource.Query,
                    new QueryCollection(),
                    CultureInfo.InvariantCulture);

            var metadataProvider = new EmptyModelMetadataProvider();
            return new DefaultModelBindingContext
            {
                ActionContext = new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
                ModelMetadata = metadataProvider.GetMetadataForType(modelType),
                ModelName = ModelName,
                ValueProvider = valueProvider,
                ModelState = new ModelStateDictionary(),
                ValidationState = new ValidationStateDictionary()
            };
        }

        private sealed class TestModelBinderProviderContext : ModelBinderProviderContext
        {
            private static readonly EmptyModelMetadataProvider EmptyMetadata = new();

            public TestModelBinderProviderContext(Type modelType)
            {
                Metadata = EmptyMetadata.GetMetadataForType(modelType);
                MetadataProvider = EmptyMetadata;
                Services = new ServiceCollection().BuildServiceProvider();
            }

            public override BindingInfo BindingInfo { get; } = new();

            public override ModelMetadata Metadata { get; }

            public override IModelMetadataProvider MetadataProvider { get; }

            public override IServiceProvider Services { get; }

            public override IModelBinder CreateBinder(ModelMetadata metadata) => new InvariantDecimalModelBinder();
        }
    }
}
