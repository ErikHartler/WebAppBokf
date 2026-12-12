using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebAppCRUD
{
    public sealed class InvariantDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            ArgumentNullException.ThrowIfNull(bindingContext);

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);
            var value = valueProviderResult.FirstValue;

            if (string.IsNullOrWhiteSpace(value))
            {
                bindingContext.Result = bindingContext.ModelMetadata.IsNullableValueType
                    ? ModelBindingResult.Success(null)
                    : ModelBindingResult.Failed();
                return Task.CompletedTask;
            }

            var normalizedValue = value.Trim()
                .Replace(" ", string.Empty)
                .Replace("\u00A0", string.Empty)
                .Replace("\u202F", string.Empty);
            var commaIndex = normalizedValue.LastIndexOf(',');
            var dotIndex = normalizedValue.LastIndexOf('.');
            if (commaIndex >= 0 && dotIndex >= 0)
            {
                normalizedValue = commaIndex > dotIndex
                    ? normalizedValue.Replace(".", string.Empty).Replace(',', '.')
                    : normalizedValue.Replace(",", string.Empty);
            }
            else if (commaIndex >= 0)
            {
                normalizedValue = normalizedValue.Replace(',', '.');
            }

            var styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse(normalizedValue, styles, CultureInfo.InvariantCulture, out var number))
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Ange ett giltigt decimaltal.");
                return Task.CompletedTask;
            }

            bindingContext.Result = ModelBindingResult.Success(number);
            return Task.CompletedTask;
        }
    }

    public sealed class InvariantDecimalModelBinderProvider : IModelBinderProvider
    {
#nullable enable
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
#nullable restore
            ArgumentNullException.ThrowIfNull(context);

            var modelType = context.Metadata.ModelType;
            var underlyingType = Nullable.GetUnderlyingType(modelType) ?? modelType;
            return underlyingType == typeof(decimal)
                ? new InvariantDecimalModelBinder()
                : null;
        }
    }
}
