namespace ShipCompany.Web.ViewModels;

public sealed class KpiCardViewModel
{
    public string Label { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;

    public string? Hint { get; init; }

    public string? Tone { get; init; }
}
