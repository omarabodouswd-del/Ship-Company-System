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
    [Display(Name = "Booking date")]
    public DateTime BookingDate { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "Cutoff date")]
    public DateTime CutoffDate { get; init; } = DateTime.UtcNow.Date.AddDays(7);

    [Display(Name = "Customer")]
    public int? CustomerId { get; init; }

    public List<SelectListItem> Customers { get; init; } = new();
    public List<SelectListItem> Voyages { get; init; } = new();
}
