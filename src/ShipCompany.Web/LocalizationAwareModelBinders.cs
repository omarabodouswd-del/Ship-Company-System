using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace ShipCompany.Web;

public sealed class FlexibleDecimalModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var modelType = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
        return modelType == typeof(decimal) ? new FlexibleDecimalModelBinder() : null;
    }
}

public sealed class FlexibleDateTimeModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var modelType = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
        return modelType == typeof(DateTime) ? new FlexibleDateTimeModelBinder() : null;
    }
}

public sealed class FlexibleDecimalModelBinder : IModelBinder
{
    private const NumberStyles DecimalStyles = NumberStyles.AllowLeadingWhite
        | NumberStyles.AllowTrailingWhite
        | NumberStyles.AllowLeadingSign
        | NumberStyles.AllowDecimalPoint;

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None) return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var rawValue = valueResult.FirstValue;
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                AddLocalizedError(bindingContext, "The field {0} is required.");
                bindingContext.Result = ModelBindingResult.Failed();
            }

            return Task.CompletedTask;
        }

        if (TryNormalize(rawValue, out var normalized)
            && decimal.TryParse(normalized, DecimalStyles, CultureInfo.InvariantCulture, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
            return Task.CompletedTask;
        }

        AddLocalizedError(bindingContext, "The field {0} must be a number.");
        bindingContext.Result = ModelBindingResult.Failed();
        return Task.CompletedTask;
    }

    private static void AddLocalizedError(ModelBindingContext bindingContext, string message)
    {
        var localizer = bindingContext.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        var fieldName = bindingContext.ModelMetadata.DisplayName ?? bindingContext.FieldName;
        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            localizer[message, localizer.Display(fieldName)].Value);
    }

    private static bool TryNormalize(string input, out string normalized)
    {
        var builder = new StringBuilder(input.Length);
        foreach (var character in input.Trim())
        {
            if (character is >= '\u0660' and <= '\u0669')
            {
                builder.Append((char)('0' + character - '\u0660'));
            }
            else if (character is >= '\u06f0' and <= '\u06f9')
            {
                builder.Append((char)('0' + character - '\u06f0'));
            }
            else if (character == '\u066b')
            {
                builder.Append('.');
            }
            else if (character == '\u066c')
            {
                continue;
            }
            else if (character == '\u2212')
            {
                builder.Append('-');
            }
            else
            {
                builder.Append(character);
            }
        }

        var value = builder.ToString();
        var lastDot = value.LastIndexOf('.');
        var lastComma = value.LastIndexOf(',');
        var hasDot = lastDot >= 0;
        var hasComma = lastComma >= 0;

        if (hasDot && hasComma)
        {
            var decimalIndex = Math.Max(lastDot, lastComma);
            normalized = string.Concat(
                value[..decimalIndex].Replace(".", string.Empty, StringComparison.Ordinal).Replace(",", string.Empty, StringComparison.Ordinal),
                ".",
                value[(decimalIndex + 1)..]);
            return true;
        }

        if (!hasDot && !hasComma)
        {
            normalized = value;
            return true;
        }

        var separator = hasDot ? '.' : ',';
        var separatorCount = value.Count(character => character == separator);
        if (separatorCount == 1)
        {
            normalized = separator == ',' ? value.Replace(',', '.') : value;
            return true;
        }

        if (!IsGroupedInteger(value, separator))
        {
            normalized = string.Empty;
            return false;
        }

        normalized = value.Replace(separator.ToString(), string.Empty, StringComparison.Ordinal);
        return true;
    }

    private static bool IsGroupedInteger(string value, char separator)
    {
        var groups = value.Split(separator);
        var first = groups[0].TrimStart('+', '-');
        if (first.Length is < 1 or > 3 || !first.All(char.IsAsciiDigit)) return false;
        return groups.Skip(1).All(group => group.Length == 3 && group.All(char.IsAsciiDigit));
    }
}

public sealed class FlexibleDateTimeModelBinder : IModelBinder
{
    private static readonly string[] IsoFormats =
    {
        "yyyy-MM-dd",
        "yyyy-MM-dd'T'HH:mm",
        "yyyy-MM-dd'T'HH:mm:ss",
        "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF",
        "yyyy-MM-dd'T'HH:mmK",
        "yyyy-MM-dd'T'HH:mm:ssK",
        "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK"
    };

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None) return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);
        var rawValue = valueResult.FirstValue;
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                AddRequiredError(bindingContext);
                bindingContext.Result = ModelBindingResult.Failed();
            }

            return Task.CompletedTask;
        }

        var parseValue = NormalizeDigits(rawValue.Trim());
        if (DateTime.TryParseExact(
                parseValue,
                IsoFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.RoundtripKind,
                out var dateTime)
            || DateTime.TryParse(
                parseValue,
                CultureInfo.CurrentCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out dateTime))
        {
            bindingContext.Result = ModelBindingResult.Success(dateTime);
            return Task.CompletedTask;
        }

        AddInvalidValueError(bindingContext, rawValue);
        bindingContext.Result = ModelBindingResult.Failed();
        return Task.CompletedTask;
    }

    private static void AddRequiredError(ModelBindingContext bindingContext)
    {
        var localizer = bindingContext.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        var fieldName = bindingContext.ModelMetadata.DisplayName ?? bindingContext.FieldName;
        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            localizer["The field {0} is required.", localizer.Display(fieldName)].Value);
    }

    private static void AddInvalidValueError(ModelBindingContext bindingContext, string value)
    {
        var localizer = bindingContext.HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        var fieldName = bindingContext.ModelMetadata.DisplayName ?? bindingContext.FieldName;
        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            localizer["The value '{0}' is not valid for {1}.", value, localizer.Display(fieldName)].Value);
    }

    private static string NormalizeDigits(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            if (character is >= '\u0660' and <= '\u0669')
            {
                builder.Append((char)('0' + character - '\u0660'));
            }
            else if (character is >= '\u06f0' and <= '\u06f9')
            {
                builder.Append((char)('0' + character - '\u06f0'));
            }
            else if (character is '\u200e' or '\u200f' or '\u061c')
            {
                continue;
            }
            else
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }
}
