using Application.Services;
using Application.Services.Recipients;
using Application.Services.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<ICorrectRecipientsService, CorrectRecipientsService>();
        serviceCollection.AddScoped<IManageRulesService, ManageRulesService>();

        return serviceCollection;
    }
}