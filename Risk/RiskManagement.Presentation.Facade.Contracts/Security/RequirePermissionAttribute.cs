#nullable enable
using System;
using System.Collections.Generic;

namespace RiskManagement.Presentation.Facade.Contracts.Security;







[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class RequirePermissionAttribute : Attribute
{
    public RequirePermissionAttribute(params string[] permissions)
    {
        if (permissions is null || permissions.Length == 0)
            throw new ArgumentException("حداقل یک دسترسی لازم است.", nameof(permissions));
        Permissions = permissions;
    }

    public IReadOnlyList<string> Permissions { get; }
}
