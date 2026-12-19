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
    public DbSet<VesselType> VesselTypes => Set<VesselType>();
    public DbSet<Port> Ports => Set<Port>();
    public DbSet<Vessel> Vessels => Set<Vessel>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<Voyage> Voyages => Set<Voyage>();
    public DbSet<CrewMember> CrewMembers => Set<CrewMember>();
    public DbSet<CrewCertification> CrewCertifications => Set<CrewCertification>();
    public DbSet<VoyageAssignment> VoyageAssignments => Set<VoyageAssignment>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Container> Containers => Set<Container>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<VesselCertificate> VesselCertificates => Set<VesselCertificate>();
    public DbSet<CargoClaim> CargoClaims => Set<CargoClaim>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<WorkHour> WorkHours => Set<WorkHour>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).UseIdentityColumn();
            entity.Property(e => e.UserName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(e => e.FullName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasIndex(e => e.UserName).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("Admin");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.Title).HasMaxLength(60);
            entity.HasOne<User>().WithOne().HasForeignKey<Admin>(e => e.UserId);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customer");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CompanyName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.HasOne<User>().WithOne().HasForeignKey<Customer>(e => e.UserId);
        });

        modelBuilder.Entity<PortAgent>(entity =>
        {
            entity.ToTable("PortAgent");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CompanyName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.PortId);
            entity.HasOne<User>().WithOne().HasForeignKey<PortAgent>(e => e.UserId);
        });

        modelBuilder.Entity<CrewManager>(entity =>
        {
            entity.ToTable("CrewManager");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.Department).HasMaxLength(80);
            entity.HasOne<User>().WithOne().HasForeignKey<CrewManager>(e => e.UserId);
        });

        ConfigureBusinessEntities(modelBuilder);
    }

    private static void ConfigureBusinessEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VesselType>(entity =>
        {
            entity.ToTable("VesselType");
            entity.HasKey(e => e.VesselTypeId);
            entity.Property(e => e.VesselTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(60).IsRequired(true);
        });

        modelBuilder.Entity<Port>(entity =>
        {
            entity.ToTable("Port");
            entity.HasKey(e => e.PortId);
            entity.Property(e => e.PortId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired(true);
            entity.Property(e => e.City).HasMaxLength(80).IsRequired(true);
            entity.Property(e => e.Country).HasMaxLength(80).IsRequired(true);
            entity.Property(e => e.Code).HasMaxLength(10).IsRequired(true);
        });

        modelBuilder.Entity<Vessel>(entity =>
        {
            entity.ToTable("Vessel");
            entity.HasKey(e => e.VesselId);
            entity.Property(e => e.VesselId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired(true);
            entity.Property(e => e.IMOCode).HasMaxLength(20).IsRequired(true);
            entity.Property(e => e.CapacityTons).HasPrecision(12, 2);
            entity.Property(e => e.CapacityVolumeM3).HasPrecision(12, 2);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.ToTable("Route");
            entity.HasKey(e => e.RouteId);
            entity.Property(e => e.RouteId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(120).IsRequired(true);
            entity.Property(e => e.DistanceNauticalMiles).HasPrecision(10, 2);
        });

        modelBuilder.Entity<RouteStop>(entity =>
        {
            entity.ToTable("RouteStop");
            entity.HasKey(e => e.RouteStopId);
            entity.Property(e => e.RouteStopId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Voyage>(entity =>
        {
            entity.ToTable("Voyage");
            entity.HasKey(e => e.VoyageId);
            entity.Property(e => e.VoyageId).ValueGeneratedOnAdd();
            entity.Property(e => e.VoyageCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<CrewMember>(entity =>
        {
            entity.ToTable("CrewMember");
            entity.HasKey(e => e.CrewMemberId);
            entity.Property(e => e.CrewMemberId).ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasMaxLength(120).IsRequired(true);
            entity.Property(e => e.Nationality).HasMaxLength(60).IsRequired(true);
            entity.Property(e => e.Position).HasMaxLength(60).IsRequired(true);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired(false);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<CrewCertification>(entity =>
        {
            entity.ToTable("CrewCertification");
            entity.HasKey(e => e.CrewCertificationId);
            entity.Property(e => e.CrewCertificationId).ValueGeneratedOnAdd();
            entity.Property(e => e.CertificationName).HasMaxLength(100).IsRequired(true);
            entity.Property(e => e.CertificationCode).HasMaxLength(40).IsRequired(true);
            entity.Property(e => e.IssuingAuthority).HasMaxLength(100).IsRequired(true);
        });

        modelBuilder.Entity<VoyageAssignment>(entity =>
        {
            entity.ToTable("VoyageAssignment");
            entity.HasKey(e => e.VoyageAssignmentId);
            entity.Property(e => e.VoyageAssignmentId).ValueGeneratedOnAdd();
            entity.Property(e => e.AssignedRole).HasMaxLength(60).IsRequired(true);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Booking");
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingId).ValueGeneratedOnAdd();
            entity.Property(e => e.BookingCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.TotalWeightTons).HasPrecision(12, 2);
            entity.Property(e => e.TotalVolumeM3).HasPrecision(12, 2);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
            entity.Property(e => e.Notes).HasMaxLength(500).IsRequired(false);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("Shipment");
            entity.HasKey(e => e.ShipmentId);
            entity.Property(e => e.ShipmentId).ValueGeneratedOnAdd();
            entity.Property(e => e.ShipmentCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.Description).HasMaxLength(300).IsRequired(false);
            entity.Property(e => e.WeightTons).HasPrecision(12, 2);
            entity.Property(e => e.VolumeM3).HasPrecision(12, 2);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<Container>(entity =>
        {
            entity.ToTable("Container");
            entity.HasKey(e => e.ContainerId);
            entity.Property(e => e.ContainerId).ValueGeneratedOnAdd();
            entity.Property(e => e.ContainerCode).HasMaxLength(20).IsRequired(true);
            entity.Property(e => e.ContainerType).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.MaxWeightTons).HasPrecision(10, 2);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoice");
            entity.HasKey(e => e.InvoiceId);
            entity.Property(e => e.InvoiceId).ValueGeneratedOnAdd();
            entity.Property(e => e.InvoiceCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.TotalAmount).HasPrecision(14, 2);
            entity.Property(e => e.PaidAmount).HasPrecision(14, 2);
            entity.Property(e => e.Currency).HasMaxLength(10).IsRequired(true);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payment");
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.PaymentId).ValueGeneratedOnAdd();
            entity.Property(e => e.PaymentCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.Amount).HasPrecision(14, 2);
            entity.Property(e => e.Method).HasMaxLength(20).IsRequired(true);
            entity.Property(e => e.Reference).HasMaxLength(60).IsRequired(false);
        });

        modelBuilder.Entity<Maintenance>(entity =>
        {
            entity.ToTable("Maintenance");
            entity.HasKey(e => e.MaintenanceId);
            entity.Property(e => e.MaintenanceId).ValueGeneratedOnAdd();
            entity.Property(e => e.MaintenanceType).HasMaxLength(60).IsRequired(true);
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired(true);
            entity.Property(e => e.Cost).HasPrecision(14, 2);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<VesselCertificate>(entity =>
        {
            entity.ToTable("VesselCertificate");
            entity.HasKey(e => e.VesselCertificateId);
            entity.Property(e => e.VesselCertificateId).ValueGeneratedOnAdd();
            entity.Property(e => e.CertificateName).HasMaxLength(100).IsRequired(true);
            entity.Property(e => e.CertificateCode).HasMaxLength(40).IsRequired(true);
            entity.Property(e => e.IssuingAuthority).HasMaxLength(100).IsRequired(true);
        });

        modelBuilder.Entity<CargoClaim>(entity =>
        {
            entity.ToTable("CargoClaim");
            entity.HasKey(e => e.CargoClaimId);
            entity.Property(e => e.CargoClaimId).ValueGeneratedOnAdd();
            entity.Property(e => e.ClaimCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.ClaimAmount).HasPrecision(14, 2);
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired(true);
            entity.Property(e => e.Status).HasMaxLength(20).IsRequired(true);
        });

        modelBuilder.Entity<Incident>(entity =>
        {
            entity.ToTable("Incident");
            entity.HasKey(e => e.IncidentId);
            entity.Property(e => e.IncidentId).ValueGeneratedOnAdd();
            entity.Property(e => e.IncidentCode).HasMaxLength(30).IsRequired(true);
            entity.Property(e => e.IncidentType).HasMaxLength(60).IsRequired(true);
            entity.Property(e => e.Severity).HasMaxLength(20).IsRequired(true);
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired(true);
        });

        modelBuilder.Entity<WorkHour>(entity =>
        {
            entity.ToTable("WorkHour");
            entity.HasKey(e => e.WorkHourId);
            entity.Property(e => e.WorkHourId).ValueGeneratedOnAdd();
            entity.Property(e => e.HoursWorked).HasPrecision(4, 2);
            entity.Property(e => e.TaskDescription).HasMaxLength(300).IsRequired(false);
        });
    }
}
