namespace ShipCompany.Web.ViewModels;

public sealed class NavigationItemViewModel
{
    public string Text { get; init; } = string.Empty;

    public string? Url { get; init; }

    public string Icon { get; init; } = string.Empty;

    public bool IsEnabled { get; init; }

    public bool IsActive { get; init; }
}
