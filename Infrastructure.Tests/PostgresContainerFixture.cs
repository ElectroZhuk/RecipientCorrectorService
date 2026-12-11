using DotNet.Testcontainers.Configurations;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Infrastructure.Tests;

public class PostgresContainerFixture : IAsyncLifetime
{
    static PostgresContainerFixture()
    {
        TestcontainersSettings.ResourceReaperEnabled = false;
    }

    public PostgreSqlContainer Container { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Container = new PostgreSqlBuilder()
            .WithDatabase("recipient_corrector")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await Container.StartAsync();

        await using var context = CreateDbContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (Container is not null)
            await Container.DisposeAsync();
    }

    public DomainRuleDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DomainRuleDbContext>()
            .UseNpgsql(Container.GetConnectionString())
            .Options;

        return new DomainRuleDbContext(options);
    }
}

[CollectionDefinition("postgres")]
public class PostgresCollection : ICollectionFixture<PostgresContainerFixture>;