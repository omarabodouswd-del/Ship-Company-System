namespace ShipCompany.Web.ViewModels;

public sealed class PageHeaderViewModel
{
    public string Title { get; init; } = string.Empty;

    public string? Subtitle { get; init; }

    public IReadOnlyList<ActionButtonViewModel> Actions { get; init; } = Array.Empty<ActionButtonViewModel>();
}
