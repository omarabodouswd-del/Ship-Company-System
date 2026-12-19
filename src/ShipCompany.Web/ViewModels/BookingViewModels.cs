using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public class BookingIndexViewModel
{
    public IReadOnlyList<BookingListRow> Rows { get; init; } = Array.Empty<BookingListRow>();
}

public class BookingDetailsViewModel
{
    public BookingListRow Row { get; init; } = null!;
    public bool CanCancel { get; init; }
}

public class BookingCreateViewModel
{
    [Required]
    [Display(Name = "Voyage")]
    public int VoyageId { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Total weight (tons)")]
    public decimal TotalWeightTons { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Total volume (m3)")]
    public decimal TotalVolumeM3 { get; init; }

    [StringLength(500)]
    [Display(Name = "Notes")]
    public string? Notes { get; init; }

    [Display(Name = "Customer")]
    public int? CustomerId { get; init; }

    public List<SelectListItem> Customers { get; init; } = new();
    public List<SelectListItem> Voyages { get; init; } = new();
}
