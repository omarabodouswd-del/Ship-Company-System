using Microsoft.EntityFrameworkCore;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Infrastructure.Data;

public sealed class ShipCompanyDbContext(DbContextOptions<ShipCompanyDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<PortAgent> PortAgents => Set<PortAgent>();
    public DbSet<CrewManager> CrewManagers => Set<CrewManager>();
    public DbSet<VesselType> VesselTypes => Set<VesselType>();
    public DbSet<Vessel> Vessels => Set<Vessel>();
    public DbSet<VesselCertificate> VesselCertificates => Set<VesselCertificate>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<Port> Ports => Set<Port>();
    public DbSet<PortFacility> PortFacilities => Set<PortFacility>();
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
            entity.HasKey(x => x.UserID);
            entity.Property(x => x.UserID).ValueGeneratedOnAdd();
            entity.Property(x => x.Username).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.Password).HasMaxLength(255).IsUnicode().IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(150).IsUnicode().IsRequired();
            entity.Property(x => x.Email).HasMaxLength(254).IsUnicode().IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30).IsUnicode();
            entity.HasIndex(x => x.Username).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("ADMIN", table => table.UseSqlOutputClause(false));
            entity.HasKey(x => x.UserID);
            entity.HasOne(x => x.User).WithOne(x => x.Admin).HasForeignKey<Admin>(x => x.UserID).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.CreatedByAdmin).WithMany(x => x.CreatedAdmins).HasForeignKey(x => x.CreatedByAdminID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("CUSTOMER", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_CUSTOMER_CustomerType", "CustomerType IN ('Individual','Company')");
            });
            entity.HasKey(x => x.UserID);
            entity.Property(x => x.CustomerType).HasMaxLength(20).IsUnicode().IsRequired();
            entity.Property(x => x.CompanyName).HasMaxLength(150).IsUnicode();
            entity.Property(x => x.TaxNumber).HasMaxLength(40).IsUnicode();
            entity.Property(x => x.Street).HasMaxLength(120).IsUnicode();
            entity.Property(x => x.City).HasMaxLength(80).IsUnicode();
            entity.Property(x => x.Country).HasMaxLength(80).IsUnicode();
            entity.HasOne(x => x.User).WithOne(x => x.Customer).HasForeignKey<Customer>(x => x.UserID).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PortAgent>(entity =>
        {
            entity.ToTable("PORT_AGENT", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_PORT_AGENT_ShiftType", "ShiftType IN ('Day','Night','Rotating')");
            });
            entity.HasKey(x => x.UserID);
            entity.Property(x => x.JobTitle).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.ShiftType).HasMaxLength(30).IsUnicode().IsRequired();
            entity.HasOne(x => x.User).WithOne(x => x.PortAgent).HasForeignKey<PortAgent>(x => x.UserID).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Port).WithMany(x => x.PortAgents).HasForeignKey(x => x.PortID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CrewManager>(entity =>
        {
            entity.ToTable("CREW_MANAGER", table => table.UseSqlOutputClause(false));
            entity.HasKey(x => x.UserID);
            entity.Property(x => x.Department).HasMaxLength(100).IsUnicode().IsRequired();
            entity.Property(x => x.OfficeLocation).HasMaxLength(120).IsUnicode();
            entity.HasOne(x => x.User).WithOne(x => x.CrewManager).HasForeignKey<CrewManager>(x => x.UserID).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VesselType>(entity =>
        {
            entity.ToTable("VESSEL_TYPE");
            entity.HasKey(x => x.TypeID);
            entity.Property(x => x.TypeName).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.Description).HasMaxLength(500).IsUnicode();
            entity.HasIndex(x => x.TypeName).IsUnique();
        });

        modelBuilder.Entity<Vessel>(entity =>
        {
            entity.ToTable("VESSEL", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_VESSEL_Capacity", "CapacityWeight > 0 AND CapacityVolume > 0 AND YearBuilt BETWEEN 1800 AND 2100");
                table.HasCheckConstraint("CK_VESSEL_Status", "Status IN ('Active','Maintenance','Retired')");
            });
            entity.HasKey(x => x.VesselID);
            entity.Property(x => x.IMONumber).HasMaxLength(12).IsUnicode().IsRequired();
            entity.Property(x => x.Name).HasMaxLength(120).IsUnicode().IsRequired();
            entity.Property(x => x.OperatorCompany).HasMaxLength(150).IsUnicode().IsRequired();
            entity.Property(x => x.CapacityWeight).HasPrecision(18, 2);
            entity.Property(x => x.CapacityVolume).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.RegisteredOn).HasColumnType("datetime2");
            entity.HasIndex(x => x.IMONumber).IsUnique();
            entity.HasOne(x => x.VesselType).WithMany(x => x.Vessels).HasForeignKey(x => x.TypeID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.RegisteredByAdmin).WithMany().HasForeignKey(x => x.RegisteredByAdminID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VesselCertificate>(entity =>
        {
            entity.ToTable("VESSEL_CERTIFICATE", table => table.HasCheckConstraint("CK_VESSEL_CERTIFICATE_Dates", "ExpiryDate >= IssueDate"));
            entity.HasKey(x => x.CertificateID);
            entity.Property(x => x.CertificateType).HasMaxLength(100).IsUnicode().IsRequired();
            entity.Property(x => x.Insurer).HasMaxLength(150).IsUnicode().IsRequired();
            entity.HasOne(x => x.Vessel).WithMany(x => x.Certificates).HasForeignKey(x => x.VesselID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MaintenanceRecord>(entity =>
        {
            entity.ToTable("MAINTENANCE_RECORD", table =>
            {
                table.HasCheckConstraint("CK_MAINTENANCE_RECORD_Cost", "Cost >= 0");
                table.HasCheckConstraint("CK_MAINTENANCE_RECORD_Status", "Status IN ('Requested','Approved','Rejected','Scheduled','InProgress','Completed','Rescheduled')");
                table.HasCheckConstraint("CK_MAINTENANCE_RECORD_Dates", "(ScheduledDate IS NULL OR ScheduledDate >= RequestDate) AND (CompletionDate IS NULL OR CompletionDate >= RequestDate)");
            });
            entity.HasKey(x => x.MaintenanceID);
            entity.Property(x => x.Description).HasMaxLength(1000).IsUnicode().IsRequired();
            entity.Property(x => x.Cost).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.HasOne(x => x.Vessel).WithMany(x => x.MaintenanceRecords).HasForeignKey(x => x.VesselID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ReviewedByAdmin).WithMany().HasForeignKey(x => x.ReviewedByAdminID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Port>(entity =>
        {
            entity.ToTable("PORT", table => table.HasCheckConstraint("CK_PORT_Coordinates", "Latitude BETWEEN -90 AND 90 AND Longitude BETWEEN -180 AND 180"));
            entity.HasKey(x => x.PortID);
            entity.Property(x => x.Name).HasMaxLength(120).IsUnicode().IsRequired();
            entity.Property(x => x.Country).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.City).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.Latitude).HasPrecision(9, 6);
            entity.Property(x => x.Longitude).HasPrecision(9, 6);
            entity.HasIndex(x => new { x.Name, x.Country }).IsUnique();
        });

        modelBuilder.Entity<PortFacility>(entity =>
        {
            entity.ToTable("PORT_FACILITIES");
            entity.HasKey(x => new { x.PortID, x.Facility });
            entity.Property(x => x.Facility).HasMaxLength(100).IsUnicode().IsRequired();
            entity.HasOne(x => x.Port).WithMany(x => x.Facilities).HasForeignKey(x => x.PortID).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.ToTable("ROUTE", table => table.HasCheckConstraint("CK_ROUTE_DistanceAndPorts", "DistanceNM > 0 AND OriginPortID <> DestinationPortID"));
            entity.HasKey(x => x.RouteID);
            entity.Property(x => x.RouteName).HasMaxLength(120).IsUnicode().IsRequired();
            entity.Property(x => x.DistanceNM).HasPrecision(12, 2);
            entity.HasIndex(x => x.RouteName).IsUnique();
            entity.HasOne(x => x.OriginPort).WithMany().HasForeignKey(x => x.OriginPortID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.DestinationPort).WithMany().HasForeignKey(x => x.DestinationPortID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.DefinedByAdmin).WithMany().HasForeignKey(x => x.DefinedByAdminID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.ToTable("ROUTE_STOP", table => table.HasCheckConstraint("CK_ROUTE_STOP_Order", "StopOrder > 0"));
            entity.HasKey(x => new { x.RouteID, x.PortID, x.StopOrder });
            entity.HasIndex(x => new { x.RouteID, x.StopOrder }).IsUnique();
            entity.HasOne(x => x.Route).WithMany(x => x.Stops).HasForeignKey(x => x.RouteID).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Port).WithMany().HasForeignKey(x => x.PortID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Voyage>(entity =>
        {
            entity.ToTable("VOYAGE", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_VOYAGE_Dates", "ArrivalDate > DepartureDate");
                table.HasCheckConstraint("CK_VOYAGE_Status", "Status IN ('Scheduled','Boarding','InTransit','Arrived','Completed','Cancelled')");
            });
            entity.HasKey(x => x.VoyageID);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.HasIndex(x => x.DepartureDate);
            entity.HasOne(x => x.Route).WithMany(x => x.Voyages).HasForeignKey(x => x.RouteID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Vessel).WithMany(x => x.Voyages).HasForeignKey(x => x.VesselID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ScheduledByAdmin).WithMany().HasForeignKey(x => x.ScheduledByAdminID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.VerifiedByAgent).WithMany().HasForeignKey(x => x.VerifiedByAgentID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("BOOKING", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_BOOKING_Status", "Status IN ('Pending','Confirmed','Cancelled','Completed')");
                table.HasCheckConstraint("CK_BOOKING_CancellationFee", "CancellationFee >= 0");
                table.HasCheckConstraint("CK_BOOKING_Dates", "CutoffDate >= BookingDate");
            });
            entity.HasKey(x => x.BookingID);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.CancellationFee).HasPrecision(18, 2);
            entity.HasOne(x => x.Customer).WithMany(x => x.Bookings).HasForeignKey(x => x.CustomerID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Voyage).WithMany(x => x.Bookings).HasForeignKey(x => x.VoyageID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("SHIPMENT", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_SHIPMENT_Cargo", "Weight > 0 AND Volume > 0 AND ContainerCount >= 0");
                table.HasCheckConstraint("CK_SHIPMENT_Status", "Status IN ('Booked','ReadyForLoading','Loaded','InTransit','Unloaded','Delivered','Delayed','Damaged')");
                table.HasCheckConstraint("CK_SHIPMENT_CustomsStatus", "CustomsStatus IN ('Pending','Cleared','Held')");
            });
            entity.HasKey(x => x.ShipmentID);
            entity.Property(x => x.CargoType).HasMaxLength(100).IsUnicode().IsRequired();
            entity.Property(x => x.Weight).HasPrecision(18, 2);
            entity.Property(x => x.Volume).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.CustomsStatus).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.CustomsDocument).HasMaxLength(500).IsUnicode();
            entity.HasOne(x => x.Booking).WithMany(x => x.Shipments).HasForeignKey(x => x.BookingID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.HandledByAgent).WithMany().HasForeignKey(x => x.HandledByAgentID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Container>(entity =>
        {
            entity.ToTable("CONTAINER", table => table.HasCheckConstraint("CK_CONTAINER_Status", "Status IN ('Available','Assigned','Loading','InTransit','Unloading','Returned','Damaged')"));
            entity.HasKey(x => x.ContainerID);
            entity.Property(x => x.ContainerNumber).HasMaxLength(20).IsUnicode().IsRequired();
            entity.Property(x => x.Size).HasMaxLength(20).IsUnicode().IsRequired();
            entity.Property(x => x.ContainerType).HasMaxLength(40).IsUnicode().IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.YardLocation).HasMaxLength(120).IsUnicode();
            entity.HasIndex(x => x.ContainerNumber).IsUnique();
            entity.HasOne(x => x.Shipment).WithMany(x => x.Containers).HasForeignKey(x => x.ShipmentID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("INVOICE", table =>
            {
                table.HasCheckConstraint("CK_INVOICE_AMOUNT", "Amount >= 0");
                table.HasCheckConstraint("CK_INVOICE_DATES", "DueDate >= IssueDate");
                table.HasCheckConstraint("CK_INVOICE_PAYMENT_STATUS", "PaymentStatus IN ('Unpaid','Partial','Paid','Overdue')");
                table.HasCheckConstraint("CK_INVOICE_PAYMENT_FIELDS", "(PaymentStatus IN ('Partial','Paid') AND PaymentDate IS NOT NULL AND PaymentMethod IS NOT NULL) OR (PaymentStatus IN ('Unpaid','Overdue') AND PaymentDate IS NULL AND PaymentMethod IS NULL)");
            });
            entity.HasKey(x => x.InvoiceID);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.PaymentStatus).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.PaymentMethod).HasMaxLength(30).IsUnicode();
            entity.HasIndex(x => x.BookingID).IsUnique();
            entity.HasIndex(x => new { x.PaymentStatus, x.DueDate });
            entity.HasOne(x => x.Booking).WithOne(x => x.Invoice).HasForeignKey<Invoice>(x => x.BookingID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CargoClaim>(entity =>
        {
            entity.ToTable("CARGO_CLAIM", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_CARGO_CLAIM_Status", "Status IN ('Submitted','UnderReview','Approved','Rejected','Resolved')");
            });
            entity.HasKey(x => x.ClaimID);
            entity.Property(x => x.ClaimType).HasMaxLength(50).IsUnicode().IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1500).IsUnicode().IsRequired();
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.Resolution).HasMaxLength(1500).IsUnicode();
            entity.HasOne(x => x.Customer).WithMany(x => x.Claims).HasForeignKey(x => x.CustomerID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Shipment).WithMany().HasForeignKey(x => x.ShipmentID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ResolvedByAdmin).WithMany().HasForeignKey(x => x.ResolvedByAdminID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PortIncident>(entity =>
        {
            entity.ToTable("PORT_INCIDENT", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_PORT_INCIDENT_Severity", "Severity IN ('Low','Medium','High','Critical')");
            });
            entity.HasKey(x => x.IncidentID);
            entity.Property(x => x.IncidentType).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1500).IsUnicode().IsRequired();
            entity.Property(x => x.Severity).HasMaxLength(20).IsUnicode().IsRequired();
            entity.HasOne(x => x.ReportedByAgent).WithMany().HasForeignKey(x => x.ReportedByAgentID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Port).WithMany().HasForeignKey(x => x.PortID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Shipment).WithMany().HasForeignKey(x => x.ShipmentID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CrewMember>(entity =>
        {
            entity.ToTable("CREW_MEMBER", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_CREW_MEMBER_Salary", "Salary >= 0");
                table.HasCheckConstraint("CK_CREW_MEMBER_Status", "Status IN ('Active','OnLeave','Retired')");
            });
            entity.HasKey(x => x.CrewID);
            entity.Property(x => x.FullName).HasMaxLength(120).IsUnicode().IsRequired();
            entity.Property(x => x.Rank).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30).IsUnicode().IsRequired();
            entity.Property(x => x.Salary).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(30).IsUnicode().IsRequired();
            entity.HasOne(x => x.RegisteredByManager).WithMany(x => x.CrewMembers).HasForeignKey(x => x.RegisteredByManagerID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Certification>(entity =>
        {
            entity.ToTable("CERTIFICATION", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_CERTIFICATION_Dates", "ExpiryDate >= IssueDate");
            });
            entity.HasKey(x => x.CertificationID);
            entity.Property(x => x.CertificationName).HasMaxLength(120).IsUnicode().IsRequired();
            entity.HasOne(x => x.CrewMember).WithMany(x => x.Certifications).HasForeignKey(x => x.CrewID).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CrewAssignment>(entity =>
        {
            entity.ToTable("VOYAGE_ASSIGNMENT", table =>
            {
                table.UseSqlOutputClause(false);
                table.HasCheckConstraint("CK_VOYAGE_ASSIGNMENT_HOURS", "HoursWorked >= 0");
            });
            entity.HasKey(x => new { x.CrewID, x.VoyageID });
            entity.Property(x => x.Role).HasMaxLength(80).IsUnicode().IsRequired();
            entity.Property(x => x.HoursWorked).HasPrecision(9, 2);
            entity.HasOne(x => x.CrewMember).WithMany(x => x.VoyageAssignments).HasForeignKey(x => x.CrewID).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Voyage).WithMany(x => x.CrewAssignments).HasForeignKey(x => x.VoyageID).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
