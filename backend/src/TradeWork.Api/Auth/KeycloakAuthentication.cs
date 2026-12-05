using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace TradeWork.Api.Auth;

internal static class KeycloakAuthentication
{
    public static IServiceCollection AddKeycloakAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IConfiguration>((options, configuration) =>
            {
                var auth = configuration.GetSection("Auth");
                options.Authority = auth["Authority"]
                    ?? throw new InvalidOperationException("Missing Auth:Authority");
                options.Audience = auth["Audience"]
                    ?? throw new InvalidOperationException("Missing Auth:Audience");
                if (auth["MetadataAddress"] is { Length: > 0 } metadataAddress)
                    options.MetadataAddress = metadataAddress;
                options.RequireHttpsMetadata = auth.GetValue("RequireHttpsMetadata", true);
                options.MapInboundClaims = false;
            });

        services.AddAuthorization();
        return services;
    }
}