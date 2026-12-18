namespace ShipCompany.Web.ViewModels;

public sealed class PaginationViewModel
{
    public int PageIndex { get; init; } = 1;

    public int TotalPages { get; init; } = 1;

    public long TotalItems { get; init; }

    public string? PreviousUrl { get; init; }

    public string? NextUrl { get; init; }
}
