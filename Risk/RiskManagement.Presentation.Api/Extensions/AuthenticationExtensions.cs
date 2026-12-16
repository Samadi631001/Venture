using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using RiskManagement.Presentation.Api.Realtime;

namespace RiskManagement.Presentation.Api;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddRiskAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var authorities = configuration.GetSection("IdentityAuthorities");
        var authority = string.IsNullOrWhiteSpace(authorities["0"]) ? configuration["Auth:Authority"] : authorities["0"];
        var audience = configuration["Auth:Audience"];
        var scope = configuration["Auth:Scope"];
        if (string.IsNullOrWhiteSpace(scope)) scope = "RiskApi";
        var requireHttps = configuration.GetValue("Auth:RequireHttpsMetadata", true);
        if (!Uri.TryCreate(authority, UriKind.Absolute, out var issuer) ||
            (issuer.Scheme != Uri.UriSchemeHttps && (requireHttps || issuer.Scheme != Uri.UriSchemeHttp)))
            throw new InvalidOperationException("Check IdentityAuthorities:0 and Auth:RequireHttpsMetadata.");

        services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.Authority = authority;
                options.RequireHttpsMetadata = requireHttps;
                options.MapInboundClaims = false;
                // The organization's scope-based SSO can issue tokens without an aud claim.
                // Deployments with an explicit resource audience keep their audience check.
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = !string.IsNullOrWhiteSpace(audience),
                    ValidAudience = audience,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token) && context.Request.Path.StartsWithSegments(NotificationsHub.Path))
                            context.Token = token;
                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("RiskAuthentication").LogWarning(
                                "Bearer validation failed for {Path}: {Reason}. Trace {TraceId}",
                                context.Request.Path, context.Exception.GetType().Name, context.HttpContext.TraceIdentifier);
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization(options => options.AddPolicy("Risk", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireAssertion(context => context.User.FindAll("scope")
                .Any(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(scope)));
        }));
        return services;
    }
}
