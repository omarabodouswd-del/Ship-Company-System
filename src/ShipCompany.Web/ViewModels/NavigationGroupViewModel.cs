namespace ShipCompany.Web.ViewModels;

public sealed class NavigationGroupViewModel
{
    public string Title { get; init; } = string.Empty;

    public IReadOnlyList<NavigationItemViewModel> Items { get; init; } = Array.Empty<NavigationItemViewModel>();
}

public sealed class NavigationItemViewModel
{
    public string Text { get; init; } = string.Empty;

    public string? Url { get; init; }

    public bool IsEnabled { get; init; }

    public bool IsActive { get; init; }
}
