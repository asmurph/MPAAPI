using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using MPAAPI.Configuration;

namespace MPAAPI.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddLdapAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(LdapAuthSettings.SectionName)
            .Get<LdapAuthSettings>() ?? new LdapAuthSettings();

        services
            .AddAuthentication(NegotiateDefaults.AuthenticationScheme)
            .AddNegotiate();

        services.AddAuthorization(options =>
        {
            if (settings.RequireAuthenticatedUser)
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            }

            if (!string.IsNullOrWhiteSpace(settings.DomainAdminsGroup))
            {
                options.AddPolicy(settings.DomainAdminsPolicyName, policy =>
                    policy.RequireRole(settings.DomainAdminsGroup));
            }
        });

        return services;
    }
}