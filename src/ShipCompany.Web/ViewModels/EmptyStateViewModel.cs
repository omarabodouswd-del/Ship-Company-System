namespace ShipCompany.Web.ViewModels;

public sealed class EmptyStateViewModel
{
    public string Title { get; init; } = "Nothing here yet";

    public string? Message { get; init; }

    public ActionButtonViewModel? Action { get; init; }
}

public sealed class AlertViewModel
{
    public string Tone { get; init; } = "info";

    public string? Title { get; init; }

    public string Message { get; init; } = string.Empty;
}
