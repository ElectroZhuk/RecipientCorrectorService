using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class DomainRuleDbContext(DbContextOptions<DomainRuleDbContext> options) : DbContext(options)
{
    public DbSet<DomainRuleEntity> DomainRules => Set<DomainRuleEntity>();
    public DbSet<DomainRuleAddressEntity> DomainRuleAddresses => Set<DomainRuleAddressEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DomainRuleEntity>();

        entity.ToTable("domain_rules");
        entity.HasIndex(e => e.Domain).IsUnique();
        entity.Property(e => e.Domain).IsRequired().HasMaxLength(30);

        entity.HasMany(e => e.Addresses)
            .WithOne(a => a.DomainRule)
            .HasForeignKey(a => a.DomainRuleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DomainRuleAddressEntity>()
            .ToTable("domain_rule_addresses")
            .HasIndex(a => new { a.DomainRuleId, a.Address, a.Kind })
            .IsUnique();
    }
}