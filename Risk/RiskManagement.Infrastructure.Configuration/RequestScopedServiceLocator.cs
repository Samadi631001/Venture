using System;
using System.Threading;
using Autofac;
using Epc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace RiskManagement.Infrastructure.Configuration;












public sealed class RequestScopedServiceLocator(ILifetimeScope root, IHttpContextAccessor httpContextAccessor) : IServiceLocator
{
    private static readonly AsyncLocal<IServiceProvider?> Ambient = new();

    public static IDisposable Use(IServiceProvider scope)
    {
        var previous = Ambient.Value;
        Ambient.Value = scope;
        return new Restore(previous);
    }

    public T Resolve<T>()
    {
        var provider = Ambient.Value ?? httpContextAccessor.HttpContext?.RequestServices;
        return provider is not null ? (T)provider.GetRequiredService(typeof(T)) : (T)root.Resolve(typeof(T));
    }

    public void Release(object obj) { }
    public void Release(Type type) { }
    public void ReleaseAll() { }

    private sealed class Restore(IServiceProvider? previous) : IDisposable
    {
        public void Dispose() => Ambient.Value = previous;
    }
}
