namespace ShipCompany.Web.ViewModels;

public sealed class ResultTableViewModel
{
    public string? Title { get; init; }

    public IReadOnlyList<string> Columns { get; init; } = Array.Empty<string>();

    public IReadOnlyList<IReadOnlyList<ResultCellViewModel>> Rows { get; init; } = Array.Empty<IReadOnlyList<ResultCellViewModel>>();

    public string EmptyTitle { get; init; } = "No records found";

    public string? EmptyMessage { get; init; }
}

public sealed class ResultCellViewModel
{
    public string? Text { get; init; }

    public string? Tone { get; init; }
}
