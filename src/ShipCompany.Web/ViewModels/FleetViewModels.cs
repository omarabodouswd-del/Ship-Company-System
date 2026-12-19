using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.ViewModels;

public class PortFormViewModel
{
    public int PortId { get; init; }

    [Required]
    [StringLength(120)]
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
    [Range(typeof(decimal), "-90", "90")]
    [Display(Name = "Latitude")]
    public decimal Latitude { get; init; }

    [Required]
    [Range(typeof(decimal), "-180", "180")]
    [Display(Name = "Longitude")]
    public decimal Longitude { get; init; }

    public Port ToEntity() => new() { PortId = PortId, Name = Name, City = City, Country = Country, Latitude = Latitude, Longitude = Longitude };
}

public class VesselTypeFormViewModel
{
    public int VesselTypeId { get; init; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Type name")]
    public string Name { get; init; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Description")]
    public string? Description { get; init; }

    public VesselType ToEntity() => new() { VesselTypeId = VesselTypeId, Name = Name, Description = Description };
}

public class VesselFormViewModel
{
    public int VesselId { get; init; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Vessel name")]
    public string Name { get; init; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "IMO number")]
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
    [Range(1970, 2030)]
    [Display(Name = "Year built")]
    public int BuildYear { get; init; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; init; } = "Active";

    public int RegisteredByAdminID { get; init; }

    public List<SelectListItem> VesselTypes { get; init; } = new();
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
        RegisteredByAdminID = RegisteredByAdminID
    };
}

public class RouteFormViewModel
{
    public int RouteId { get; init; }

    [Required]
    [StringLength(200)]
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

    public int DefinedByAdminID { get; init; }

    public List<SelectListItem> Ports { get; init; } = new();

    public ShipCompany.Domain.Entities.Route ToEntity() => new()
    {
        RouteId = RouteId,
        Name = Name,
        OriginPortId = OriginPortId,
        DestinationPortId = DestinationPortId,
        DistanceNauticalMiles = DistanceNauticalMiles,
        DefinedByAdminID = DefinedByAdminID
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
    [Display(Name = "Assigned on")]
    public DateTime AssignedOn { get; init; } = DateTime.UtcNow.Date;
}

public class VesselCertificateFormViewModel
{
    public int CertificateId { get; init; }

    [Required]
    [Display(Name = "Vessel")]
    public int VesselId { get; init; }

    public string VesselName { get; init; } = string.Empty;

    [Required]
    [StringLength(80)]
    [Display(Name = "Certificate type")]
    public string CertificateType { get; init; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Insurer")]
    public string? Insurer { get; init; }

    [Required]
    [Display(Name = "Issue date")]
    public DateTime IssueDate { get; init; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "Expiry date")]
    public DateTime ExpiryDate { get; init; } = DateTime.UtcNow.Date.AddYears(1);
}

public class VesselCertificateIndexViewModel
{
    public int? VesselId { get; init; }
    public IReadOnlyList<VesselCertificateRow> Rows { get; init; } = Array.Empty<VesselCertificateRow>();
}
