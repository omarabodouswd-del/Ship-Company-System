namespace ShipCompany.Web.ViewModels;

public sealed class ResultPageViewModel
{
    public string PageTitle { get; init; } = string.Empty;

    public string? PageSubtitle { get; init; }

    public OperationResultViewModel Result { get; init; } = new();

    public IReadOnlyList<KeyValuePair<string, string?>> Summary { get; init; } = Array.Empty<KeyValuePair<string, string?>>();

    public IReadOnlyList<ValidationIssueViewModel> Issues { get; init; } = Array.Empty<ValidationIssueViewModel>();

    public IReadOnlyList<FilterSummaryViewModel> Filters { get; init; } = Array.Empty<FilterSummaryViewModel>();

    public IReadOnlyList<KpiCardViewModel> Kpis { get; init; } = Array.Empty<KpiCardViewModel>();

    public ResultTableViewModel? Table { get; init; }

    public ResultChartViewModel? Chart { get; init; }

    public PaginationViewModel? Pagination { get; init; }

    public IReadOnlyList<ActionButtonViewModel> Actions { get; init; } = Array.Empty<ActionButtonViewModel>();

    public AlertViewModel? Alert { get; init; }
}
