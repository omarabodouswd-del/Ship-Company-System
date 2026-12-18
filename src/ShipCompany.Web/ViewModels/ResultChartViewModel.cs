namespace ShipCompany.Web.ViewModels;

public sealed class ResultChartViewModel
{
    public string Title { get; init; } = string.Empty;

    public string CanvasId { get; init; } = "result-chart";

    public string Type { get; init; } = "bar";

    public IReadOnlyList<string> Labels { get; init; } = Array.Empty<string>();

    public IReadOnlyList<decimal> Values { get; init; } = Array.Empty<decimal>();

    public string ValueLabel { get; init; } = string.Empty;
}
