namespace ShipCompany.Web.ViewModels;

public sealed class ActionButtonViewModel
{
    public string Text { get; init; } = string.Empty;

    public string? Url { get; init; }

    public string Variant { get; init; } = "secondary";

    public string? ConfirmMessage { get; init; }

    public bool IsPrint { get; init; }
}
