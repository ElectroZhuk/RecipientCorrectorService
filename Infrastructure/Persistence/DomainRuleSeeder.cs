using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class DomainRuleSeeder
{
    public static void SeedDomainRules(this IServiceScope scope)
    {
        var db = scope.ServiceProvider.GetRequiredService<DomainRuleDbContext>();

        if (db.DomainRules.Any())
            return;

        db.DomainRules.AddRange(
            new DomainRuleEntity
            {
                Id = Guid.NewGuid(),
                Domain = "tbank.ru",
                Addresses =
                [
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Exclude, Address = "i.ivanov@tbank.ru" },
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Include, Address = "t.tbankovich@tbank.ru" },
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Include, Address = "v.veronickovna@tbank.ru" }
                ]
            },
            new DomainRuleEntity
            {
                Id = Guid.NewGuid(),
                Domain = "alfa.com",
                Addresses =
                [
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Exclude, Address = "s.sergeev@alfa.com" },
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Exclude, Address = "a.andreev@alfa.com" },
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Include, Address = "v.vladislavovich@alfa.com" }
                ]
            },
            new DomainRuleEntity
            {
                Id = Guid.NewGuid(),
                Domain = "vtb.ru",
                Addresses =
                [
                    new DomainRuleAddressEntity { Id = Guid.NewGuid(), Kind = AddressKind.Include, Address = "a.aleksandrov@vtb.ru" }
                ]
            });

        db.SaveChanges();
    }
}