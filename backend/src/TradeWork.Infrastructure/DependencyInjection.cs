using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradeWork.Application.Abstractions;
using TradeWork.Infrastructure.Users;

namespace TradeWork.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(sp => DbConnectionFactory.FromConfiguration(sp.GetRequiredService<IConfiguration>()));
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}