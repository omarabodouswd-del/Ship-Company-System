using Microsoft.EntityFrameworkCore;

namespace ShipCompany.Infrastructure.Persistence;

public class ShipCompanyDbContext : DbContext
{
    public ShipCompanyDbContext(DbContextOptions<ShipCompanyDbContext> options)
        : base(options)
    {
    }
}
