using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TradeWork.Application.Accounts;

namespace TradeWork.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<CreateMyAccountHandler>();
        services.AddScoped<GetMyAccountHandler>();
        return services;
    }
}