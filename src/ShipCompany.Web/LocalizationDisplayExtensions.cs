using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Localization;

namespace ShipCompany.Web;

public static class LocalizationDisplayExtensions
{
    private static readonly HashSet<string> SeededPortFacilities = new(StringComparer.Ordinal)
    {
        "Container Terminal",
        "Dry Bulk",
        "Customs",
        "Bunkering",
        "Warehouses",
        "Ro-Ro",
        "Oil Terminal",
        "Passenger Terminal"
    };

    private static readonly HashSet<string> FixedStatuses = new(StringComparer.Ordinal)
    {
        "Active", "OnLeave", "Retired", "Maintenance", "Scheduled", "Boarding", "Departed", "Arrived", "Delayed", "Cancelled",
        "Requested", "Approved", "Rejected", "InProgress", "Completed", "Rescheduled", "Submitted", "UnderReview", "Resolved",
        "Pending", "Cleared", "Held", "Booked", "ReadyForLoading", "Loaded", "InTransit", "Unloaded", "Delivered", "Damaged",
        "Available", "Assigned", "Loading", "Unloading", "Returned", "Low", "Medium", "High", "Critical", "Paid", "Partial", "Unpaid", "Overdue", "Confirmed"
    };

    private static readonly HashSet<string> FixedAccountRoles = new(StringComparer.Ordinal)
    {
        "Admin", "Customer", "PortAgent", "CrewManager", "Unassigned"
    };

    private static readonly IReadOnlyDictionary<int, string> SeededPortNames = new Dictionary<int, string>
    {
        [1] = "Alexandria",
        [2] = "Damietta",
        [3] = "East Port Said",
        [4] = "Dekheila",
        [5] = "Abu Qir",
        [6] = "Port Said",
        [7] = "Safaga",
        [8] = "Sokhna",
        [9] = "Arish",
        [10] = "Adabiya",
        [11] = "Suez",
        [12] = "Hurghada",
        [13] = "Sharm El Sheikh",
        [14] = "Petroleum Basin",
        [15] = "Piraeus",
        [16] = "Rotterdam",
        [17] = "Jeddah"
    };

    private static readonly IReadOnlyDictionary<int, (string Name, int OriginPortID, int DestinationPortID)> SeededRouteNames = new Dictionary<int, (string Name, int OriginPortID, int DestinationPortID)>
    {
        [1] = ("Alexandria to Piraeus", 1, 15),
        [2] = ("Damietta to Rotterdam", 2, 16),
        [3] = ("Port Said to Jeddah", 6, 17),
        [4] = ("Alexandria to Damietta", 1, 2),
        [5] = ("Port Said to Suez", 6, 11),
        [6] = ("Sokhna to Safaga", 8, 7),
        [7] = ("Damietta to Sokhna", 2, 8),
        [8] = ("Alexandria to Port Said", 1, 6)
    };

    private static readonly IReadOnlyDictionary<int, (string Name, string Description)> SeededVesselTypes = new Dictionary<int, (string Name, string Description)>
    {
        [1] = ("Oil Tanker", "Oil products vessel with segregated liquid cargo tanks."),
        [2] = ("Crude Oil Tanker", "Large tanker designed for crude petroleum cargo."),
        [3] = ("Bulk Carrier", "Dry bulk vessel for grain, minerals, and raw materials."),
        [4] = ("General Cargo", "Multipurpose vessel for breakbulk and project cargo."),
        [5] = ("Container Vessel", "Cellular vessel for containerized cargo."),
        [6] = ("Passenger Vessel", "Passenger vessel operating regional maritime services."),
        [7] = ("Ro-Ro Ferry", "Roll-on roll-off vessel for vehicles and wheeled cargo."),
        [8] = ("Tug", "Harbor and coastal towing vessel."),
        [9] = ("AHTS Offshore Supply", "Anchor-handling tug supply and offshore support vessel."),
        [10] = ("Dredger", "Dredging vessel supporting canal and harbor works.")
    };

    public static string Display(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;

        var exact = localizer[value];
        if (!exact.ResourceNotFound) return exact.Value;

        var parts = value.Split(" · ", StringSplitOptions.None);
        if (parts.Length > 1) return string.Join(" · ", parts.Select(part => DisplayPart(localizer, part)));

        return DisplayPart(localizer, value);
    }

    public static string DisplayRoute(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        return value ?? string.Empty;
    }

    public static string DisplayKnownStatus(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !FixedStatuses.Contains(value)) return value ?? string.Empty;
        var localized = localizer[value];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplayStatusWithOperator(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        var parts = value.Split(" · ", 2, StringSplitOptions.None);
        return parts.Length == 2
            ? $"{localizer.DisplayKnownStatus(parts[0])} · {parts[1]}"
            : localizer.DisplayKnownStatus(value);
    }

    public static string DisplaySeededPortFacility(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        if (!SeededPortFacilities.Contains(value)) return value;

        var localized = localizer[value];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplaySeededPortName(this IStringLocalizer<SharedResource> localizer, int portId, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        if (!SeededPortNames.TryGetValue(portId, out var seeded)
            || !string.Equals(value, seeded, StringComparison.Ordinal))
        {
            return value;
        }

        var localized = localizer[seeded];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplaySeededRouteName(this IStringLocalizer<SharedResource> localizer, int routeId, int originPortId, int destinationPortId, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        if (!SeededRouteNames.TryGetValue(routeId, out var seeded)
            || seeded.OriginPortID != originPortId
            || seeded.DestinationPortID != destinationPortId
            || !string.Equals(value, seeded.Name, StringComparison.Ordinal))
        {
            return value;
        }

        var localized = localizer[seeded.Name];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplayVesselTypeName(this IStringLocalizer<SharedResource> localizer, int typeId, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        if (!SeededVesselTypes.TryGetValue(typeId, out var seeded)
            || !string.Equals(value, seeded.Name, StringComparison.Ordinal))
        {
            return value;
        }

        var localized = localizer[seeded.Name];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplayVesselTypeDescription(this IStringLocalizer<SharedResource> localizer, int typeId, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return localizer["No description"].Value;
        if (!SeededVesselTypes.TryGetValue(typeId, out var seeded)
            || !string.Equals(value, seeded.Description, StringComparison.Ordinal))
        {
            return value;
        }

        var localized = localizer[seeded.Description];
        return localized.ResourceNotFound ? value : localized.Value;
    }

    public static string DisplayMessage(this IStringLocalizer<SharedResource> localizer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;

        var exact = localizer[value];
        if (!exact.ResourceNotFound) return exact.Value;

        var missingEntity = Regex.Match(value, "^(.+) was not found$");
        if (missingEntity.Success) return localizer["{0} was not found", localizer[missingEntity.Groups[1].Value].Value].Value;

        var invalidValueForField = Regex.Match(value, "^The value '(.+)' is not valid for (.+)\\.$");
        if (invalidValueForField.Success)
        {
            return localizer["The value '{0}' is not valid for {1}.", invalidValueForField.Groups[1].Value, localizer.Display(invalidValueForField.Groups[2].Value)].Value;
        }

        var invalidValue = Regex.Match(value, "^The value '(.+)' is (not valid|invalid)\\.$");
        if (invalidValue.Success)
        {
            var key = invalidValue.Groups[2].Value == "invalid" ? "The value '{0}' is invalid." : "The value '{0}' is not valid.";
            return localizer[key, invalidValue.Groups[1].Value].Value;
        }

        var unsavedEntity = Regex.Match(value, "^(.+) change was not saved$");
        if (unsavedEntity.Success) return localizer["{0} change was not saved", localizer[unsavedEntity.Groups[1].Value].Value].Value;

        var resolutionNote = Regex.Match(value, "^A resolution note is required for the (.+) decision\\. No claim fields were changed\\. Return to claims, reselect this decision, enter a note, and resubmit\\.$");
        if (resolutionNote.Success)
        {
            return localizer["A resolution note is required for the {0} decision. No claim fields were changed. Return to claims, reselect this decision, enter a note, and resubmit.", localizer[resolutionNote.Groups[1].Value].Value].Value;
        }

        var decision = Regex.Match(value, "^The (.+) decision was committed and reloaded from SQL Server\\.$");
        if (decision.Success) return localizer["The {0} decision was committed and reloaded from SQL Server.", localizer[decision.Groups[1].Value].Value].Value;

        var nauticalDistance = Regex.Match(value, "^(.+) nautical miles$");
        if (nauticalDistance.Success) return localizer["{0} nautical miles", nauticalDistance.Groups[1].Value].Value;

        return localizer.Display(value);
    }

    public static string DisplaySummaryValue(this IStringLocalizer<SharedResource> localizer, string key, string? value, string? displayCulture)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;

        var sourceCulture = displayCulture is "ar" or "en" ? CultureInfo.GetCultureInfo(displayCulture) : CultureInfo.GetCultureInfo("en");
        var targetCulture = CultureInfo.CurrentCulture;
        if (key == "Route") return value;
        if (key is "Status" or "Shipment status" or "Customs status" or "Payment status") return localizer.DisplayKnownStatus(value);
        if (key == "Role" && FixedAccountRoles.Contains(value)) return localizer[value].Value;
        if (key == "Account type" && (value is "Individual" or "Company")) return localizer[value].Value;
        if (key == "Resolution note" && (value is "Recorded" or "Not recorded")) return localizer[value].Value;

        var dateKey = key is "Expiry" or "Departure" or "Arrival" or "Review date" or "Resolved on" or "Paid on" or "Date" or "Changed";
        var dateTime = default(DateTime);
        var hasDate = dateKey && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime);
        if (dateKey && !hasDate) hasDate = DateTime.TryParse(value, sourceCulture, DateTimeStyles.AllowWhiteSpaces, out dateTime);
        if (hasDate)
        {
            var dateOnly = (key is "Expiry" or "Departure") && !value.Contains(':') && !value.Contains('T');
            return dateTime.ToString(dateOnly ? "d" : "g", targetCulture);
        }

        var format = key switch
        {
            "Distance" or "Stop order" => "N0",
            "Amount" or "Cost" or "Hours" or "Invoice amount" or "Monthly salary" or "Weight" or "Volume" => "N2",
            _ => string.Empty
        };
        if (format.Length == 0) return value;

        var suffix = key switch
        {
            "Distance" => " nautical miles",
            "Weight" => " t",
            "Volume" => " m³",
            _ => string.Empty
        };
        if (suffix.Length > 0 && !value.EndsWith(suffix, StringComparison.Ordinal)) return value;
        var numericValue = suffix.Length > 0 ? value[..^suffix.Length].TrimEnd() : value;
        if (!decimal.TryParse(numericValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var number)
            && !decimal.TryParse(numericValue, NumberStyles.Number, sourceCulture, out number))
        {
            return value;
        }

        var formattedNumber = number.ToString(format, targetCulture);
        return key == "Distance"
            ? localizer["{0} nautical miles", formattedNumber].Value
            : $"{formattedNumber}{suffix}";
    }

    private static string DisplayPart(IStringLocalizer<SharedResource> localizer, string value)
    {
        var exact = localizer[value];
        return exact.ResourceNotFound ? value : exact.Value;
    }
}
