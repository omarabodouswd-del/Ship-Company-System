using Microsoft.EntityFrameworkCore;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Persistence;

internal sealed class TestEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
}

internal sealed class TestContext : ShipCompanyDbContext
{
    public TestContext(DbContextOptions<ShipCompanyDbContext> options)
        : base(options)
    {
    }

    public DbSet<TestEntity> TestEntities => Set<TestEntity>();
}

public class RepositoryTests
{
    private static TestContext CreateContext(string name)
    {
        var options = new DbContextOptionsBuilder<ShipCompanyDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new TestContext(options);
    }

    [Fact]
    public async Task AddAsync_PersistsThroughUnitOfWork()
    {
        await using var context = CreateContext(nameof(AddAsync_PersistsThroughUnitOfWork));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);

        await repository.AddAsync(new TestEntity { Name = "Alexandria" });
        await unitOfWork.SaveChangesAsync();

        Assert.Equal(1, await repository.CountAsync());
    }

    [Fact]
    public async Task GetAsync_ReturnsSavedEntity()
    {
        await using var context = CreateContext(nameof(GetAsync_ReturnsSavedEntity));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);
        await repository.AddAsync(new TestEntity { Name = "Port Said" });
        await unitOfWork.SaveChangesAsync();

        var entity = await repository.GetAsync(1);

        Assert.NotNull(entity);
        Assert.Equal("Port Said", entity.Name);
    }

    [Fact]
    public async Task ListAsync_FiltersByPredicate()
    {
        await using var context = CreateContext(nameof(ListAsync_FiltersByPredicate));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);
        await repository.AddAsync(new TestEntity { Name = "Damietta" });
        await repository.AddAsync(new TestEntity { Name = "Suez" });
        await unitOfWork.SaveChangesAsync();

        var result = await repository.ListAsync(entity => entity.Name == "Suez");

        Assert.Single(result);
        Assert.Equal("Suez", result[0].Name);
    }

    [Fact]
    public async Task Update_ChangesPersistedName()
    {
        await using var context = CreateContext(nameof(Update_ChangesPersistedName));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);
        await repository.AddAsync(new TestEntity { Name = "Aqaba" });
        await unitOfWork.SaveChangesAsync();

        var entity = await repository.GetAsync(1);
        Assert.NotNull(entity);
        entity.Name = "Jeddah";
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync();

        var updated = await repository.GetAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("Jeddah", updated.Name);
    }

    [Fact]
    public async Task Remove_DeletesEntity()
    {
        await using var context = CreateContext(nameof(Remove_DeletesEntity));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);
        await repository.AddAsync(new TestEntity { Name = "Piraeus" });
        await unitOfWork.SaveChangesAsync();

        var entity = await repository.GetAsync(1);
        Assert.NotNull(entity);
        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync();

        Assert.Equal(0, await repository.CountAsync());
    }

    [Fact]
    public async Task AnyAsync_DetectsExistingRows()
    {
        await using var context = CreateContext(nameof(AnyAsync_DetectsExistingRows));
        var repository = new Repository<TestEntity>(context);
        var unitOfWork = new UnitOfWork(context);
        await repository.AddAsync(new TestEntity { Name = "Rotterdam" });
        await unitOfWork.SaveChangesAsync();

        Assert.True(await repository.AnyAsync(entity => entity.Name == "Rotterdam"));
        Assert.False(await repository.AnyAsync(entity => entity.Name == "Hamburg"));
    }
}
