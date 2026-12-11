using Api.Dtos.Rules;
using Application.Dtos;
using Application.Models;

namespace Api.Mapping;

public static class RulesMapper
{
    public static CreateRuleDto ToApplication(this CreateRuleRequest source) => 
        new()
        {
            Domain = source.Domain,
            ExcludeAddresses = source.ExcludeAddresses ?? [],
            IncludeAddresses = source.IncludeAddresses ?? []
        };

    public static GetRuleResponse ToGetResponse(this GetRuleDto dto) => 
        new(dto.Id, dto.Domain, dto.ExcludeAddresses, dto.IncludeAddresses);
}