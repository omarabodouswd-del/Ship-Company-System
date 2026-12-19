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
    [StringLength(30)]
    [Display(Name = "Shipment code")]
    public string ShipmentCode { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Booking")]
    public int BookingId { get; init; }

    [StringLength(300)]
    [Display(Name = "Description")]
    public string? Description { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Weight (tons)")]
    public decimal WeightTons { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Volume (m3)")]
    public decimal VolumeM3 { get; init; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "Pending";

    public List<SelectListItem> Bookings { get; init; } = new();
    public List<SelectListItem> Statuses { get; init; } = new();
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
    [StringLength(20)]
    [Display(Name = "Container code")]
    public string ContainerCode { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Container type")]
    public string ContainerType { get; init; } = "20ft Standard";

    [Required]
    [Range(typeof(decimal), "0.01", "99999999.99")]
    [Display(Name = "Max weight (tons)")]
    public decimal MaxWeightTons { get; init; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "Empty";

    [Display(Name = "Current shipment")]
    public int? CurrentShipmentId { get; init; }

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
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    [Display(Name = "Total amount")]
    public decimal TotalAmount { get; init; }

    [Required]
    [Display(Name = "Currency")]
    public string Currency { get; init; } = "USD";

    public List<SelectListItem> Bookings { get; init; } = new();
    public List<SelectListItem> Currencies { get; init; } = new();
}

public class InvoiceDetailsViewModel
{
    public InvoiceListRow Row { get; init; } = null!;
    public IReadOnlyList<PaymentListRow> Payments { get; init; } = Array.Empty<PaymentListRow>();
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
    public string Method { get; init; } = "BankTransfer";

    [StringLength(60)]
    [Display(Name = "Reference")]
    public string? Reference { get; init; }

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
    [Display(Name = "Claim date")]
    public DateTime ClaimDate { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    [Display(Name = "Claim amount")]
    public decimal ClaimAmount { get; init; }

    [Required]
    [StringLength(500)]
    [Display(Name = "Description")]
    public string Description { get; init; } = string.Empty;

    public List<SelectListItem> Shipments { get; init; } = new();
}

public class ClaimDetailsViewModel
{
    public ClaimListRow Row { get; init; } = null!;
    public IReadOnlyList<string> LegalDecisions { get; init; } = Array.Empty<string>();
}
