using Domain.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDockerDataAccess(this IServiceCollection serviceCollection,
        IConfigurationManager config)
    {
        return serviceCollection.AddDataAccess(config, "Docker");
    }
    
    public static void ApplyMigrations(this IServiceScope scope)
    {
        var context = scope.ServiceProvider.GetRequiredService<DomainRuleDbContext>();
    
        context.Database.Migrate();
        
        scope.Dispose();
    }
    
    private static IServiceCollection AddDataAccess(this IServiceCollection serviceCollection, IConfigurationManager configuration, string connectionStringPath)
    {
        serviceCollection.AddDbContext<DomainRuleDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(connectionStringPath));
        });
        serviceCollection.AddScoped<IDomainRulesRepository, DomainRulesRepository>();

        return serviceCollection;
    }
}