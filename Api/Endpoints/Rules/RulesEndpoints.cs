using Api.Dtos.Rules;
using Api.Mapping;
using Application.Services.Rules;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace Api.Endpoints.Rules;

public static class RulesEndpoints
{
    public static void MapRulesEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api/v1/rules")
            .AddFluentValidationAutoValidation();

        group.MapPost("/create", CreateAsync);
        group.MapGet("/{id:Guid}", GetAsync);
        group.MapGet("/find/{domain}", FindAsync);
        group.MapDelete("/{id:Guid}", DeleteAsync);
        group.MapPost("/{ruleId:Guid}/addresses/exclude/add", AddExcludeAddressesAsync);
        group.MapPost("/{ruleId:Guid}/addresses/exclude/remove/", RemoveExcludeAddressesAsync);
        group.MapPost("/{ruleId:Guid}/addresses/include/add/", AddIncludeAddressesAsync);
        group.MapPost("/{ruleId:Guid}/addresses/include/remove/", RemoveIncludeAddressesAsync);
    }

    private static async Task<GetRuleResponse> CreateAsync(CreateRuleRequest request, IManageRulesService rulesService, CancellationToken ct)
    {
        var created = await rulesService.Create(request.ToApplication(), ct);

        return created.ToGetResponse();
    }

    private static async Task<GetRuleResponse> GetAsync(Guid id, IManageRulesService rulesService, CancellationToken ct)
    {
        var found = await rulesService.Get(id, ct);

        return found.ToGetResponse();
    }

    private static async Task<GetRuleResponse?> FindAsync(string domain, IManageRulesService rulesService,
        CancellationToken ct)
    {
        var foundRule = await rulesService.Find(domain, ct);

        return foundRule?.ToGetResponse();
    }

    private static async Task DeleteAsync(Guid id, IManageRulesService rulesService, CancellationToken ct)
    {
        await rulesService.Delete(id, ct);
    }

    private static async Task<GetRuleResponse> AddExcludeAddressesAsync(Guid ruleId, UpdateAddressesRequest addresses,
        IManageRulesService rulesService, CancellationToken ct)
    {
        var updatedRule = await rulesService.AddExcludeAddresses(ruleId, addresses.Addresses, ct);

        return updatedRule.ToGetResponse();
    }
    
    private static async Task<GetRuleResponse> RemoveExcludeAddressesAsync(Guid ruleId, UpdateAddressesRequest addresses,
        IManageRulesService rulesService, CancellationToken ct)
    {
        var updatedRule = await rulesService.RemoveExcludeAddresses(ruleId, addresses.Addresses, ct);

        return updatedRule.ToGetResponse();
    }
    
    private static async Task<GetRuleResponse> AddIncludeAddressesAsync(Guid ruleId, UpdateAddressesRequest addresses,
        IManageRulesService rulesService, CancellationToken ct)
    {
        var updatedRule = await rulesService.AddIncludeAddresses(ruleId, addresses.Addresses, ct);

        return updatedRule.ToGetResponse();
    }
    
    private static async Task<GetRuleResponse> RemoveIncludeAddressesAsync(Guid ruleId, UpdateAddressesRequest addresses,
        IManageRulesService rulesService, CancellationToken ct)
    {
        var updatedRule = await rulesService.RemoveIncludeAddresses(ruleId, addresses.Addresses, ct);

        return updatedRule.ToGetResponse();
    }
}