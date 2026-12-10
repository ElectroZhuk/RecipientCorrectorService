using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class DomainRuleDbContext(DbContextOptions<DomainRuleDbContext> options) : DbContext(options)
{
    public DbSet<DomainRuleEntity> DomainRules => Set<DomainRuleEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DomainRuleEntity>();

        entity.ToTable("domain_rules");
        
        entity.HasIndex(e => e.Domain).IsUnique();
        
        entity.Property(e => e.Domain).IsRequired().HasMaxLength(30);
        entity.Property(e => e.ExcludeAddresses).IsRequired().HasColumnType("jsonb");
        entity.Property(e => e.IncludeAddresses).IsRequired().HasColumnType("jsonb");
    }
}