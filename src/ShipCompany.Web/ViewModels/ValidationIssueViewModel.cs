namespace ShipCompany.Web.ViewModels;

public sealed class ValidationIssueViewModel
{
    public string? Field { get; init; }

    public string Message { get; init; } = string.Empty;

    public string Severity { get; init; } = "error";
}
