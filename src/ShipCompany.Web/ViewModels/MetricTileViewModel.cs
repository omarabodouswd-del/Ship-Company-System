namespace ShipCompany.Web.ViewModels;

public sealed class MetricTileViewModel
{
    public string Label { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;

    public string Sub { get; init; } = string.Empty;

    public string Icon { get; init; } = string.Empty;

    public string IconTone { get; init; } = "cyan";

    public bool PreviewSnapshot { get; init; }
}
