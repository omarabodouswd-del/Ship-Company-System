using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public class ShipmentIndexViewModel
{
    public IReadOnlyList<ShipmentListRow> Rows { get; init; } = Array.Empty<ShipmentListRow>();
}

public class ShipmentFormViewModel
{
    public int ShipmentId { get; init; }

    [Required]
    [Display(Name = "Booking")]
    public int BookingId { get; init; }

    [Required]
    [Display(Name = "Handled by agent")]
    public int HandledByAgentID { get; init; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Cargo type")]
    public string CargoType { get; init; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Weight (tons)")]
    public decimal Weight { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Volume (m3)")]
    public decimal Volume { get; init; }

    [Required]
    [Range(1, 500)]
    [Display(Name = "Container count")]
    public int ContainerCount { get; init; } = 1;

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "Received";

    [Required]
    [Display(Name = "Customs status")]
    public string CustomsStatus { get; init; } = "Pending";

    [StringLength(80)]
    [Display(Name = "Customs document")]
    public string? CustomsDocument { get; init; }

    public List<SelectListItem> Bookings { get; init; } = new();
    public List<SelectListItem> Agents { get; init; } = new();
    public List<SelectListItem> Statuses { get; init; } = new();
    public List<SelectListItem> CustomsStatuses { get; init; } = new();
}

public class ShipmentDetailsViewModel
{
    public ShipmentListRow Row { get; init; } = null!;
    public IReadOnlyList<string> LegalTransitions { get; init; } = Array.Empty<string>();
}

public class ContainerIndexViewModel
{
    public IReadOnlyList<ContainerListRow> Rows { get; init; } = Array.Empty<ContainerListRow>();
}

public class ContainerFormViewModel
{
    public int ContainerId { get; init; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Container number")]
    public string ContainerNumber { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Size")]
    public string Size { get; init; } = "20ft";

    [Required]
    [Display(Name = "Container type")]
    public string ContainerType { get; init; } = "Dry";

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "At Yard";

    [StringLength(40)]
    [Display(Name = "Yard location")]
    public string? YardLocation { get; init; }

    [Display(Name = "Shipment")]
    public int? ShipmentId { get; init; }

    public List<SelectListItem> Sizes { get; init; } = new();
    public List<SelectListItem> Types { get; init; } = new();
    public List<SelectListItem> Statuses { get; init; } = new();
    public List<SelectListItem> Shipments { get; init; } = new();
}

public class InvoiceIndexViewModel
{
    public IReadOnlyList<InvoiceListRow> Rows { get; init; } = Array.Empty<InvoiceListRow>();
}

public class InvoiceFormViewModel
{
    [Required]
    [Display(Name = "Booking")]
    public int BookingId { get; init; }

    [Required]
    [Display(Name = "Issue date")]
    public DateTime IssueDate { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "Due date")]
    public DateTime DueDate { get; init; } = DateTime.UtcNow.Date.AddDays(14);

    [Required]
    [Range(typeof(decimal), "0", "999999999999.99")]
    [Display(Name = "Amount")]
    public decimal Amount { get; init; }

    public List<SelectListItem> Bookings { get; init; } = new();
}

public class InvoiceDetailsViewModel
{
    public InvoiceListRow Row { get; init; } = null!;
}

public class PaymentFormViewModel
{
    [Required]
    public int InvoiceId { get; init; }

    [Required]
    [Display(Name = "Payment date")]
    public DateTime PaymentDate { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    [Display(Name = "Amount")]
    public decimal Amount { get; init; }

    [Required]
    [Display(Name = "Method")]
    public string Method { get; init; } = "Bank Transfer";

    public List<SelectListItem> Methods { get; init; } = new();
}

public class ClaimIndexViewModel
{
    public IReadOnlyList<ClaimListRow> Rows { get; init; } = Array.Empty<ClaimListRow>();
}

public class ClaimFormViewModel
{
    [Required]
    [Display(Name = "Shipment")]
    public int ShipmentId { get; init; }

    [Required]
    [Display(Name = "Customer")]
    public int CustomerId { get; init; }

    [Required]
    [StringLength(50)]
    [Display(Name = "Claim type")]
    public string ClaimType { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Claim date")]
    public DateTime ClaimDate { get; init; } = DateTime.UtcNow.Date;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; init; }

    public List<SelectListItem> Shipments { get; init; } = new();
    public List<SelectListItem> Customers { get; init; } = new();
}

public class ClaimDetailsViewModel
{
    public ClaimListRow Row { get; init; } = null!;
    public IReadOnlyList<string> LegalDecisions { get; init; } = Array.Empty<string>();

    [StringLength(500)]
    [Display(Name = "Resolution note")]
    public string? Resolution { get; init; }
}
