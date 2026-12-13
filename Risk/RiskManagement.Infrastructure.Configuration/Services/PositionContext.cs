using Microsoft.AspNetCore.Http;
using RiskManagement.Presentation.Facade.Contracts.Security;
namespace RiskManagement.Infrastructure.Configuration;
public sealed class PositionContext(IHttpContextAccessor accessor, ActingIdentityResolver resolver)
    : IPositionContext, IFacadePermissionGuard
{
    private readonly HashSet<string> granted = [];
    private HttpContext Http => accessor.HttpContext ?? throw new UnauthorizedAccessException();
    private static Guid Parse(string? text) => Guid.TryParse(text,out var id) ? id : Guid.Empty;
    public Guid UserGuid => Parse(Http.User.FindFirst("id")?.Value ?? Http.User.FindFirst("sub")?.Value);
    public Guid Active => Parse(Http.User.FindFirst("activatedPosition")?.Value);
    private Guid? verified;
    public Guid PositionGuid => verified ?? throw new UnauthorizedAccessException();

    public async ValueTask<bool> IsGrantedAsync(IReadOnlyList<string> anyOf, CancellationToken cancellationToken = default)
    {
        foreach (var permission in anyOf)
        {
            if (granted.Contains(permission)) return true;
            var position = await resolver.Resolve(UserGuid,Active,Parse(Http.Request.Headers["X-Acting-User"]),
                Parse(Http.Request.Headers["X-Position-Guid"]),permission,Http.RequestAborted);
            if(position is null || (verified.HasValue && verified != position)) continue;
            verified = position;
            granted.Add(permission);
            return true;
        }
        return false;
    }
}
