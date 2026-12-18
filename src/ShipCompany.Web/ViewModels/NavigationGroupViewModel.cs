namespace ShipCompany.Web.ViewModels;

public sealed class NavigationGroupViewModel
{
    public string Title { get; init; } = string.Empty;

    public IReadOnlyList<NavigationItemViewModel> Items { get; init; } = Array.Empty<NavigationItemViewModel>();
}
