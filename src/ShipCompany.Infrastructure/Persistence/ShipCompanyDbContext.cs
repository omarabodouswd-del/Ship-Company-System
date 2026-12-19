using Microsoft.EntityFrameworkCore;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Persistence;

public class ShipCompanyDbContext : DbContext
{
    public ShipCompanyDbContext(DbContextOptions<ShipCompanyDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PortAgent> PortAgents => Set<PortAgent>();
    public DbSet<CrewManager> CrewManagers => Set<CrewManager>();
    public DbSet<Port> Ports => Set<Port>();
    public DbSet<PortFacility> PortFacilities => Set<PortFacility>();
    public DbSet<VesselType> VesselTypes => Set<VesselType>();
    public DbSet<Vessel> Vessels => Set<Vessel>();
    public DbSet<VesselCertificate> VesselCertificates => Set<VesselCertificate>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<Voyage> Voyages => Set<Voyage>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Container> Containers => Set<Container>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<CargoClaim> CargoClaims => Set<CargoClaim>();
    public DbSet<PortIncident> PortIncidents => Set<PortIncident>();
    public DbSet<CrewMember> CrewMembers => Set<CrewMember>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<CrewAssignment> CrewAssignments => Set<CrewAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("USER");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID").UseIdentityColumn();
            entity.Property(e => e.UserName).HasColumnName("Username").HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("Password").HasMaxLength(255).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PhoneNumber).HasColumnName("Phone").HasMaxLength(30);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2");
            entity.HasIndex(e => e.UserName).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("ADMIN");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID").ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime2");
            entity.Property(e => e.CreatedByAdminID);
            entity.HasOne<User>().WithOne().HasForeignKey<Admin>(e => e.UserId);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("CUSTOMER");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID").ValueGeneratedNever();
            entity.Property(e => e.CustomerType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CompanyName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.TaxNumber).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(150);
            entity.Property(e => e.City).HasMaxLength(80);
            entity.Property(e => e.Country).HasMaxLength(80);
            entity.HasIndex(e => e.TaxNumber).IsUnique();
            entity.HasOne<User>().WithOne().HasForeignKey<Customer>(e => e.UserId);
        });

        modelBuilder.Entity<PortAgent>(entity =>
        {
            entity.ToTable("PORT_AGENT");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID").ValueGeneratedNever();
            entity.Property(e => e.JobTitle).HasMaxLength(80);
            entity.Property(e => e.ShiftType).HasMaxLength(20).IsRequired();
            entity.Property(e => e.StartDate).HasColumnType("date");
            entity.Property(e => e.PortId).HasColumnName("PortID");
            entity.HasOne<User>().WithOne().HasForeignKey<PortAgent>(e => e.UserId);
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.PortId);
        });

        modelBuilder.Entity<CrewManager>(entity =>
        {
            entity.ToTable("CREW_MANAGER");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("UserID").ValueGeneratedNever();
            entity.Property(e => e.Department).HasMaxLength(80);
            entity.Property(e => e.OfficeLocation).HasMaxLength(80);
            entity.HasOne<User>().WithOne().HasForeignKey<CrewManager>(e => e.UserId);
        });

        modelBuilder.Entity<Port>(entity =>
        {
            entity.ToTable("PORT");
            entity.HasKey(e => e.PortId);
            entity.Property(e => e.PortId).HasColumnName("PortID").UseIdentityColumn();
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Country).HasMaxLength(80).IsRequired();
            entity.Property(e => e.City).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Latitude).HasPrecision(9, 6);
            entity.Property(e => e.Longitude).HasPrecision(9, 6);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<PortFacility>(entity =>
        {
            entity.ToTable("PORT_FACILITIES");
            entity.HasKey(e => new { e.PortId, e.Facility });
            entity.Property(e => e.PortId).HasColumnName("PortID");
            entity.Property(e => e.Facility).HasMaxLength(80).IsRequired();
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.PortId);
        });

        modelBuilder.Entity<VesselType>(entity =>
        {
            entity.ToTable("VESSEL_TYPE");
            entity.HasKey(e => e.VesselTypeId);
            entity.Property(e => e.VesselTypeId).HasColumnName("TypeID").UseIdentityColumn();
            entity.Property(e => e.Name).HasColumnName("TypeName").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Vessel>(entity =>
        {
            entity.ToTable("VESSEL");
            entity.HasKey(e => e.VesselId);
            entity.Property(e => e.VesselId).HasColumnName("VesselID").UseIdentityColumn();
            entity.Property(e => e.IMOCode).HasColumnName("IMONumber").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired();
            entity.Property(e => e.CapacityTons).HasColumnName("CapacityWeight").HasPrecision(12, 2);
            entity.Property(e => e.CapacityVolumeM3).HasColumnName("CapacityVolume").HasPrecision(12, 2);
            entity.Property(e => e.BuildYear).HasColumnName("YearBuilt");
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.VesselTypeId).HasColumnName("TypeID");
            entity.Property(e => e.RegisteredByAdminID);
            entity.Property(e => e.RegisteredOn).HasColumnType("datetime2");
            entity.HasIndex(e => e.IMOCode).IsUnique();
            entity.HasOne<VesselType>().WithMany().HasForeignKey(e => e.VesselTypeId);
            entity.HasOne<Admin>().WithMany().HasForeignKey(e => e.RegisteredByAdminID);
        });

        modelBuilder.Entity<VesselCertificate>(entity =>
        {
            entity.ToTable("VESSEL_CERTIFICATE");
            entity.HasKey(e => e.CertificateId);
            entity.Property(e => e.CertificateId).HasColumnName("CertificateID").UseIdentityColumn();
            entity.Property(e => e.VesselId).HasColumnName("VesselID");
            entity.Property(e => e.CertificateType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Insurer).HasMaxLength(120);
            entity.Property(e => e.IssueDate).HasColumnType("date");
            entity.Property(e => e.ExpiryDate).HasColumnType("date");
            entity.HasOne<Vessel>().WithMany().HasForeignKey(e => e.VesselId);
        });

        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.ToTable("MAINTENANCE_RECORD");
            entity.HasKey(e => e.MaintenanceId);
            entity.Property(e => e.MaintenanceId).HasColumnName("MaintenanceID").UseIdentityColumn();
            entity.Property(e => e.VesselId).HasColumnName("VesselID");
            entity.Property(e => e.ReviewedByAdminID);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.RequestDate).HasColumnType("date");
            entity.Property(e => e.ScheduledDate).HasColumnType("date");
            entity.Property(e => e.CompletionDate).HasColumnType("date");
            entity.Property(e => e.Cost).HasPrecision(12, 2);
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.ReviewedOn).HasColumnType("datetime2");
            entity.HasOne<Vessel>().WithMany().HasForeignKey(e => e.VesselId);
            entity.HasOne<Admin>().WithMany().HasForeignKey(e => e.ReviewedByAdminID);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.ToTable("ROUTE");
            entity.HasKey(e => e.RouteId);
            entity.Property(e => e.RouteId).HasColumnName("RouteID").UseIdentityColumn();
            entity.Property(e => e.Name).HasColumnName("RouteName").HasMaxLength(200).IsRequired();
            entity.Property(e => e.DistanceNauticalMiles).HasColumnName("DistanceNM").HasPrecision(10, 2);
            entity.Property(e => e.OriginPortId).HasColumnName("OriginPortID");
            entity.Property(e => e.DestinationPortId).HasColumnName("DestinationPortID");
            entity.Property(e => e.DefinedByAdminID);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.OriginPortId);
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.DestinationPortId);
            entity.HasOne<Admin>().WithMany().HasForeignKey(e => e.DefinedByAdminID);
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.ToTable("ROUTE_STOP");
            entity.HasKey(e => new { e.RouteId, e.PortId, e.StopOrder });
            entity.Property(e => e.RouteId).HasColumnName("RouteID");
            entity.Property(e => e.PortId).HasColumnName("PortID");
            entity.HasIndex(e => new { e.RouteId, e.StopOrder }).IsUnique();
            entity.HasOne<Route>().WithMany().HasForeignKey(e => e.RouteId);
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.PortId);
        });

        modelBuilder.Entity<Voyage>(entity =>
        {
            entity.ToTable("VOYAGE");
            entity.HasKey(e => e.VoyageId);
            entity.Property(e => e.VoyageId).HasColumnName("VoyageID").UseIdentityColumn();
            entity.Property(e => e.RouteId).HasColumnName("RouteID");
            entity.Property(e => e.VesselId).HasColumnName("VesselID");
            entity.Property(e => e.ScheduledByAdminID);
            entity.Property(e => e.VerifiedByAgentID);
            entity.Property(e => e.DepartureDate).HasColumnType("date");
            entity.Property(e => e.ArrivalDate).HasColumnType("date");
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.DepartureApproved).IsRequired();
            entity.Property(e => e.ScheduledOn).HasColumnType("datetime2");
            entity.Property(e => e.VerifiedOn).HasColumnType("datetime2");
            entity.HasOne<Route>().WithMany().HasForeignKey(e => e.RouteId);
            entity.HasOne<Vessel>().WithMany().HasForeignKey(e => e.VesselId);
            entity.HasOne<Admin>().WithMany().HasForeignKey(e => e.ScheduledByAdminID);
            entity.HasOne<PortAgent>().WithMany().HasForeignKey(e => e.VerifiedByAgentID);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("BOOKING");
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingId).HasColumnName("BookingID").UseIdentityColumn();
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.VoyageId).HasColumnName("VoyageID");
            entity.Property(e => e.BookingDate).HasColumnType("date");
            entity.Property(e => e.CutoffDate).HasColumnType("date");
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CancellationFee).HasPrecision(12, 2);
            entity.Property(e => e.BookedOn).HasColumnType("datetime2");
            entity.HasOne<Customer>().WithMany().HasForeignKey(e => e.CustomerId);
            entity.HasOne<Voyage>().WithMany().HasForeignKey(e => e.VoyageId);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("SHIPMENT");
            entity.HasKey(e => e.ShipmentId);
            entity.Property(e => e.ShipmentId).HasColumnName("ShipmentID").UseIdentityColumn();
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.HandledByAgentID);
            entity.Property(e => e.CargoType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Weight).HasPrecision(12, 2);
            entity.Property(e => e.Volume).HasPrecision(12, 2);
            entity.Property(e => e.ContainerCount);
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CustomsStatus).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CustomsDocument).HasMaxLength(80);
            entity.Property(e => e.HandledOn).HasColumnType("datetime2");
            entity.HasOne<Booking>().WithMany().HasForeignKey(e => e.BookingId);
            entity.HasOne<PortAgent>().WithMany().HasForeignKey(e => e.HandledByAgentID);
        });

        modelBuilder.Entity<Container>(entity =>
        {
            entity.ToTable("CONTAINER");
            entity.HasKey(e => e.ContainerId);
            entity.Property(e => e.ContainerId).HasColumnName("ContainerID").UseIdentityColumn();
            entity.Property(e => e.ShipmentId).HasColumnName("ShipmentID");
            entity.Property(e => e.ContainerNumber).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Size).HasMaxLength(10).IsRequired();
            entity.Property(e => e.ContainerType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.YardLocation).HasMaxLength(40);
            entity.Property(e => e.AssignedOn).HasColumnType("datetime2");
            entity.HasIndex(e => e.ContainerNumber).IsUnique();
            entity.HasOne<Shipment>().WithMany().HasForeignKey(e => e.ShipmentId);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("INVOICE");
            entity.HasKey(e => e.InvoiceId);
            entity.Property(e => e.InvoiceId).HasColumnName("InvoiceID").UseIdentityColumn();
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.Amount).HasPrecision(12, 2);
            entity.Property(e => e.IssueDate).HasColumnType("date");
            entity.Property(e => e.DueDate).HasColumnType("date");
            entity.Property(e => e.PaymentStatus).HasMaxLength(20).IsRequired();
            entity.Property(e => e.PaymentMethod).HasMaxLength(40);
            entity.Property(e => e.PaymentDate).HasColumnType("date");
            entity.HasIndex(e => e.BookingId).IsUnique();
            entity.HasOne<Booking>().WithMany().HasForeignKey(e => e.BookingId);
        });

        modelBuilder.Entity<CargoClaim>(entity =>
        {
            entity.ToTable("CARGO_CLAIM");
            entity.HasKey(e => e.ClaimId);
            entity.Property(e => e.ClaimId).HasColumnName("ClaimID").UseIdentityColumn();
            entity.Property(e => e.CustomerId).HasColumnName("CustomerID");
            entity.Property(e => e.ShipmentId).HasColumnName("ShipmentID");
            entity.Property(e => e.ResolvedByAdminID);
            entity.Property(e => e.ClaimType).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ClaimDate).HasColumnType("date");
            entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Resolution).HasMaxLength(500);
            entity.Property(e => e.ResolvedOn).HasColumnType("date");
            entity.HasOne<Customer>().WithMany().HasForeignKey(e => e.CustomerId);
            entity.HasOne<Shipment>().WithMany().HasForeignKey(e => e.ShipmentId);
            entity.HasOne<Admin>().WithMany().HasForeignKey(e => e.ResolvedByAdminID);
        });

        modelBuilder.Entity<PortIncident>(entity =>
        {
            entity.ToTable("PORT_INCIDENT");
            entity.HasKey(e => e.IncidentId);
            entity.Property(e => e.IncidentId).HasColumnName("IncidentID").UseIdentityColumn();
            entity.Property(e => e.ReportedByAgentID);
            entity.Property(e => e.PortId).HasColumnName("PortID");
            entity.Property(e => e.ShipmentId).HasColumnName("ShipmentID");
            entity.Property(e => e.IncidentType).HasMaxLength(80).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IncidentDate).HasColumnType("date");
            entity.Property(e => e.Severity).HasMaxLength(20).IsRequired();
            entity.HasOne<PortAgent>().WithMany().HasForeignKey(e => e.ReportedByAgentID);
            entity.HasOne<Port>().WithMany().HasForeignKey(e => e.PortId);
            entity.HasOne<Shipment>().WithMany().HasForeignKey(e => e.ShipmentId);
        });

        modelBuilder.Entity<CrewMember>(entity =>
        {
            entity.ToTable("CREW_MEMBER");
            entity.HasKey(e => e.CrewMemberId);
            entity.Property(e => e.CrewMemberId).HasColumnName("CrewID").UseIdentityColumn();
            entity.Property(e => e.RegisteredByManagerID);
            entity.Property(e => e.FullName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Position).HasColumnName("Rank").HasMaxLength(60).IsRequired();
            entity.Property(e => e.PhoneNumber).HasColumnName("Phone").HasMaxLength(30);
            entity.Property(e => e.Salary).HasPrecision(12, 2);
            entity.Property(e => e.HireDate).HasColumnType("date");
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
            entity.Property(e => e.RegisteredOn).HasColumnType("datetime2");
            entity.HasOne<CrewManager>().WithMany().HasForeignKey(e => e.RegisteredByManagerID);
        });

        modelBuilder.Entity<Certification>(entity =>
        {
            entity.ToTable("CERTIFICATION");
            entity.HasKey(e => e.CertificationId);
            entity.Property(e => e.CertificationId).HasColumnName("CertificationID").UseIdentityColumn();
            entity.Property(e => e.CrewMemberId).HasColumnName("CrewID");
            entity.Property(e => e.CertificationName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.IssueDate).HasColumnType("date");
            entity.Property(e => e.ExpiryDate).HasColumnType("date");
            entity.HasOne<CrewMember>().WithMany().HasForeignKey(e => e.CrewMemberId);
        });

        modelBuilder.Entity<CrewAssignment>(entity =>
        {
            entity.ToTable("CREW_ASSIGNMENT");
            entity.HasKey(e => new { e.CrewMemberId, e.VoyageId });
            entity.Property(e => e.CrewMemberId).HasColumnName("CrewID");
            entity.Property(e => e.VoyageId).HasColumnName("VoyageID");
            entity.Property(e => e.Role).HasMaxLength(60).IsRequired();
            entity.Property(e => e.AssignedOn).HasColumnType("date");
            entity.Property(e => e.HoursWorked).HasPrecision(8, 2);
            entity.HasOne<CrewMember>().WithMany().HasForeignKey(e => e.CrewMemberId);
            entity.HasOne<Voyage>().WithMany().HasForeignKey(e => e.VoyageId);
        });
    }
}
