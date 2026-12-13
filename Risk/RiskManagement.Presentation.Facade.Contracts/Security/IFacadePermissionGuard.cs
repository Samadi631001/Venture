#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace RiskManagement.Presentation.Facade.Contracts.Security;





public interface IFacadePermissionGuard
{

    ValueTask<bool> IsGrantedAsync(IReadOnlyList<string> anyOf, CancellationToken cancellationToken = default);
}

public sealed class FacadePermissionDeniedException(MethodInfo method, IReadOnlyList<string> required)
    : UnauthorizedAccessException($"دسترسی لازم برای {method.DeclaringType?.Name}.{method.Name} وجود ندارد: {string.Join(" | ", required)}")
{
    public IReadOnlyList<string> Required { get; } = required;
}
