using ShipCompany.Application.Abstractions;

namespace ShipCompany.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ShipCompanyDbContext _dbContext;

    public UnitOfWork(ShipCompanyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
