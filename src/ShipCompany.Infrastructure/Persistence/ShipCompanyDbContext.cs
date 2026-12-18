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
    }
}
