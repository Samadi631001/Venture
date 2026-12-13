#nullable enable
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace RiskManagement.Presentation.Facade.Contracts.Security;






public class PermissionGuardedProxy<TFacade> : DispatchProxy where TFacade : class
{
    public const string DeniedMessage = "شما به این عملیات دسترسی ندارید.";

    private static readonly MethodInfo GuardTaskOfT =
        typeof(PermissionGuardedProxy<TFacade>).GetMethod(nameof(GuardAsyncOfT), BindingFlags.NonPublic | BindingFlags.Instance)!;

    private TFacade _inner = null!;
    private IFacadePermissionGuard _guard = null!;
    private readonly ConcurrentDictionary<MethodInfo, IReadOnlyList<string>?> _requirements = new();

    public static TFacade Wrap(TFacade inner, IFacadePermissionGuard guard)
    {
        var proxy = Create<TFacade, PermissionGuardedProxy<TFacade>>();
        var self = (PermissionGuardedProxy<TFacade>)(object)proxy;
        self._inner = inner;
        self._guard = guard;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod is null) throw new ArgumentNullException(nameof(targetMethod));

        var required = _requirements.GetOrAdd(targetMethod, ResolveRequirement);
        if (required is null) return Forward(targetMethod, args);

        var returnType = targetMethod.ReturnType;
        if (returnType == typeof(Task))
            return GuardAsync(targetMethod, args, required);

        if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
            return GuardTaskOfT.MakeGenericMethod(returnType.GetGenericArguments()[0])
                               .Invoke(this, new object?[] { targetMethod, args, required });

        // متد هم‌گام
        if (!_guard.IsGrantedAsync(required).AsTask().GetAwaiter().GetResult())
            throw new FacadePermissionDeniedException(targetMethod, required);
        return Forward(targetMethod, args);
    }

    private async Task GuardAsync(MethodInfo method, object?[]? args, IReadOnlyList<string> required)
    {
        if (!await _guard.IsGrantedAsync(required).ConfigureAwait(false))
            throw new FacadePermissionDeniedException(method, required);
        await ((Task)Forward(method, args)!).ConfigureAwait(false);
    }

    private async Task<T> GuardAsyncOfT<T>(MethodInfo method, object?[]? args, IReadOnlyList<string> required)
    {
        if (!await _guard.IsGrantedAsync(required).ConfigureAwait(false))
            return Denied<T>(method, required);
        return await ((Task<T>)Forward(method, args)!).ConfigureAwait(false);
    }

    private static T Denied<T>(MethodInfo method, IReadOnlyList<string> required)
    {
        var type = typeof(T);
        if (type.IsGenericType && type.Name.StartsWith("Result`", StringComparison.Ordinal))
        {
            var dataType = type.GetGenericArguments()[0];
            var failure = type.GetMethod("Failure", BindingFlags.Public | BindingFlags.Static, null,
                new[] { dataType, typeof(string) }, null);
            if (failure is not null)
            {
                var data = dataType.IsValueType ? Activator.CreateInstance(dataType) : null;
                return (T)failure.Invoke(null, new[] { data, DeniedMessage })!;
            }
        }
        throw new FacadePermissionDeniedException(method, required);
    }

    private object? Forward(MethodInfo method, object?[]? args)
    {
        try { return method.Invoke(_inner, args); }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw; // unreachable
        }
    }

    private IReadOnlyList<string>? ResolveRequirement(MethodInfo interfaceMethod)
    {
        var implType = _inner.GetType();
        MethodInfo? implMethod = null;
        if (interfaceMethod.DeclaringType is { IsInterface: true } declaring)
        {
            var map = implType.GetInterfaceMap(declaring);
            var idx = Array.IndexOf(map.InterfaceMethods, interfaceMethod);
            if (idx >= 0) implMethod = map.TargetMethods[idx];
        }
        implMethod ??= implType.GetMethod(interfaceMethod.Name,
            interfaceMethod.GetParameters().Select(p => p.ParameterType).ToArray());

        var attribute = implMethod?.GetCustomAttribute<RequirePermissionAttribute>(inherit: true)
                        ?? implType.GetCustomAttribute<RequirePermissionAttribute>(inherit: true);
        return attribute?.Permissions;
    }
}
