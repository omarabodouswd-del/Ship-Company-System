using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.ViewModels;

public class PortFormViewModel
{
    public int PortId { get; init; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Port name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "City")]
    public string City { get; init; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Country")]
    public string Country { get; init; } = string.Empty;

    [Required]
    [StringLength(10)]
    [Display(Name = "Code")]
    public string Code { get; init; } = string.Empty;

    public Port ToEntity() => new() { PortId = PortId, Name = Name, City = City, Country = Country, Code = Code };
}

public class VesselTypeFormViewModel
{
    public int VesselTypeId { get; init; }

    [Required]
    [StringLength(60)]
    [Display(Name = "Type name")]
    public string Name { get; init; } = string.Empty;

    public VesselType ToEntity() => new() { VesselTypeId = VesselTypeId, Name = Name };
}

public class VesselFormViewModel
{
    public int VesselId { get; init; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Vessel name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "IMO code")]
    public string IMOCode { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Vessel type")]
    public int VesselTypeId { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Capacity (tons)")]
    public decimal CapacityTons { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    [Display(Name = "Capacity (m3)")]
    public decimal CapacityVolumeM3 { get; init; }

    [Required]
    [Range(1990, 2026)]
    [Display(Name = "Build year")]
    public int BuildYear { get; init; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "Active";

    [Required]
    [Display(Name = "Home port")]
    public int HomePortId { get; init; }

    public List<SelectListItem> VesselTypes { get; init; } = new();
    public List<SelectListItem> Ports { get; init; } = new();
    public List<SelectListItem> Statuses { get; init; } = new();

    public Vessel ToEntity() => new()
    {
        VesselId = VesselId,
        Name = Name,
        IMOCode = IMOCode,
        VesselTypeId = VesselTypeId,
        CapacityTons = CapacityTons,
        CapacityVolumeM3 = CapacityVolumeM3,
        BuildYear = BuildYear,
        Status = Status,
        HomePortId = HomePortId
    };
}

public class RouteFormViewModel
{
    public int RouteId { get; init; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Route name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Origin port")]
    public int OriginPortId { get; init; }

    [Required]
    [Display(Name = "Destination port")]
    public int DestinationPortId { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "99999999.99")]
    [Display(Name = "Distance (nautical miles)")]
    public decimal DistanceNauticalMiles { get; init; }

    [Required]
    [Range(1, 100000)]
    [Display(Name = "Estimated duration (hours)")]
    public int EstimatedDurationHours { get; init; }

    [Display(Name = "Active")]
    public bool IsActive { get; init; } = true;

    public List<SelectListItem> Ports { get; init; } = new();

    public ShipCompany.Domain.Entities.Route ToEntity() => new()
    {
        RouteId = RouteId,
        Name = Name,
        OriginPortId = OriginPortId,
        DestinationPortId = DestinationPortId,
        DistanceNauticalMiles = DistanceNauticalMiles,
        EstimatedDurationHours = EstimatedDurationHours,
        IsActive = IsActive
    };
}

public class RouteDetailsViewModel
{
    public RouteListRow Route { get; init; } = null!;
    public IReadOnlyList<RouteStopRow> Stops { get; init; } = Array.Empty<RouteStopRow>();
    public List<SelectListItem> Ports { get; init; } = new();
}

public class RouteStopFormViewModel
{
    [Required]
    public int RouteId { get; init; }

    [Required]
    [Display(Name = "Port")]
    public int PortId { get; init; }

    [Required]
    [Range(1, 100)]
    [Display(Name = "Stop order")]
    public int StopOrder { get; init; }
}

public class VoyageFormViewModel
{
    public int VoyageId { get; init; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Voyage code")]
    public string VoyageCode { get; init; } = string.Empty;

    [Required]
    [Display(Name = "Route")]
    public int RouteId { get; init; }

    [Required]
    [Display(Name = "Vessel")]
    public int VesselId { get; init; }

    [Required]
    [Display(Name = "Departure")]
    public DateTime DepartureDate { get; init; } = DateTime.UtcNow.AddDays(1);

    [Required]
    [Display(Name = "Arrival")]
    public DateTime ArrivalDate { get; init; } = DateTime.UtcNow.AddDays(8);

    public List<SelectListItem> Routes { get; init; } = new();
    public List<SelectListItem> Vessels { get; init; } = new();
}

public class VoyageDetailsViewModel
{
    public VoyageScheduleRow Voyage { get; init; } = null!;
    public IReadOnlyList<string> LegalTransitions { get; init; } = Array.Empty<string>();
    public IReadOnlyList<AssignmentRow> Assignments { get; init; } = Array.Empty<AssignmentRow>();
    public List<SelectListItem> CrewMembers { get; init; } = new();
}

public class AssignCrewFormViewModel
{
    [Required]
    public int VoyageId { get; init; }

    [Required]
    [Display(Name = "Crew member")]
    public int CrewMemberId { get; init; }

    [Required]
    [StringLength(60)]
    [Display(Name = "Role on voyage")]
    public string AssignedRole { get; init; } = string.Empty;

    [Required]
    [Display(Name = "From")]
    public DateTime AssignmentStart { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "To")]
    public DateTime AssignmentEnd { get; init; } = DateTime.UtcNow.Date.AddDays(7);
}
