using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RiskManagement.Presentation.Facade.Contracts.Security;
namespace RiskManagement.Presentation.Api.Filters;
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class RequirePermissionAttribute(params string[] permissions) : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        if (!await http.RequestServices.GetRequiredService<IFacadePermissionGuard>().IsGrantedAsync(permissions,http.RequestAborted))
            context.Result = new ForbidResult();
    }
}
