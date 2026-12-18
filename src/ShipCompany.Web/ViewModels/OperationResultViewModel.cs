namespace ShipCompany.Web.ViewModels;

public enum OperationResultStatus
{
    Success,
    Failed,
    Conflict,
    ValidationError,
    AccessDenied,
    Info
}

public sealed class OperationResultViewModel
{
    public OperationResultStatus Status { get; init; } = OperationResultStatus.Info;

    public string Title { get; init; } = string.Empty;

    public string? Message { get; init; }

    public string? ReferenceNumber { get; init; }

    public DateTime? Timestamp { get; init; }

    public string StatusTone => Status switch
    {
        OperationResultStatus.Success => "success",
        OperationResultStatus.Failed => "danger",
        OperationResultStatus.ValidationError => "danger",
        OperationResultStatus.Conflict => "warning",
        OperationResultStatus.AccessDenied => "warning",
        _ => "info"
    };

    public string StatusLabel => Status switch
    {
        OperationResultStatus.ValidationError => "Validation error",
        OperationResultStatus.AccessDenied => "Access denied",
        _ => Status.ToString()
    };

    public string StatusIconGlyph => Status switch
    {
        OperationResultStatus.Success => "✓",
        OperationResultStatus.Info => "i",
        _ => "!"
    };
}
