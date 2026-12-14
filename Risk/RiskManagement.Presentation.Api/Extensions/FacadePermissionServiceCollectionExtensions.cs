#nullable enable
using System;
using System.Linq;
using System.Reflection;
using RiskManagement.Presentation.Facade.Contracts.Security;
using Microsoft.Extensions.DependencyInjection;

namespace RiskManagement.Presentation.Api.Extensions;

public static class FacadePermissionServiceCollectionExtensions
{
    /// <summary>
    /// Facade هایی را که متدهای [RequirePermission] دارند با <see cref="PermissionGuardedProxy{TFacade}"/> دکوره می‌کند.
    /// باید بعد از ثبت خود Facade ها صدا زده شود. مثال (Program.cs):
    /// <code>
    /// builder.Services.AddFacadePermissionGuard&lt;YourFacadePermissionGuard&gt;(
    ///     typeof(RiskTypeCommandFacade).Assembly,   // RiskManagement.Presentation.Facade
    ///     typeof(RiskTypeQueryFacade).Assembly);    // RiskManagement.Presentation.Facade.Query
    /// </code>
    /// فقط ثبت‌هایی که با <c>ImplementationType</c> انجام شده‌اند (AddScoped&lt;IFoo, Foo&gt;) پوشش داده می‌شوند.
    /// </summary>
    public static IServiceCollection AddFacadePermissionGuard<TGuard>(
        this IServiceCollection services, params Assembly[] facadeAssemblies)
        where TGuard : class, IFacadePermissionGuard
    {
        services.AddScoped<IFacadePermissionGuard, TGuard>();

        var targets = services
            .Where(d => d.ServiceType.IsInterface
                        && d.ImplementationType is not null
                        && facadeAssemblies.Contains(d.ImplementationType.Assembly)
                        && HasRequirement(d.ImplementationType))
            .ToList();

        foreach (var descriptor in targets)
        {
            services.Remove(descriptor);
            var implementation = descriptor.ImplementationType!;
            var wrap = typeof(PermissionGuardedProxy<>).MakeGenericType(descriptor.ServiceType)
                .GetMethod(nameof(PermissionGuardedProxy<object>.Wrap), BindingFlags.Public | BindingFlags.Static)!;

            services.Add(new ServiceDescriptor(descriptor.ServiceType, sp =>
            {
                var inner = ActivatorUtilities.CreateInstance(sp, implementation);
                return wrap.Invoke(null, new[] { inner, sp.GetRequiredService<IFacadePermissionGuard>() })!;
            }, descriptor.Lifetime));
        }
        return services;
    }

    private static bool HasRequirement(Type implementation) =>
        implementation.GetCustomAttribute<RequirePermissionAttribute>() is not null
        || implementation.GetMethods(BindingFlags.Public | BindingFlags.Instance)
               .Any(m => m.GetCustomAttribute<RequirePermissionAttribute>() is not null);
}
