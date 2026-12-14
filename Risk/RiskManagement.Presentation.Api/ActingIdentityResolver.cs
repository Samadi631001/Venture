using RiskManagement.Common.Security;
using RiskManagement.Domain.Shared.Access;

namespace RiskManagement.Presentation.Api;

public sealed class ActingIdentityResolver(IHttpContextAccessor accessor, IUserManagement directory)
    : IActingIdentityResolver
{
    private Task<ActingIdentity>? identity;
    public Task<ActingIdentity> ResolveAsync(CancellationToken ct = default) => identity ??= LoadAsync(ct);

    private async Task<ActingIdentity> LoadAsync(CancellationToken ct)
    {
        var http = accessor.HttpContext ?? throw new UnauthorizedAccessException();
        static Guid Parse(string? text) => Guid.TryParse(text, out var id) ? id : Guid.Empty;
        var tokenUser = Parse(http.User.FindFirst("id")?.Value ?? http.User.FindFirst("sub")?.Value);
        var active = Parse(http.User.FindFirst("activatedPosition")?.Value);
        var actor = Parse(http.Request.Headers["X-Acting-User"]);
        var position = Parse(http.Request.Headers["X-Position-Guid"]);
        if (http.Request.Path.StartsWithSegments(Realtime.NotificationsHub.Path))
        {
            if (actor == Guid.Empty) actor = Parse(http.Request.Query["actingUser"]);
            if (actor == Guid.Empty) actor = tokenUser;
            if (position == Guid.Empty) position = Parse(http.Request.Query["positionGuid"]);
        }
        var grants = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var denied = new ActingIdentity(tokenUser, Guid.Empty, null, false, false, false, grants);
        if (tokenUser == Guid.Empty || active == Guid.Empty || position == Guid.Empty || actor == Guid.Empty)
            return denied;
        var matches = (await directory.Positions(tokenUser, active, ct)).Where(x =>
            x.PositionGuid == position && x.UserGuid == actor && (x.IsDelegate ? x.Id > 0 : actor == tokenUser)).ToArray();
        if (matches.Length != 1) return denied;
        foreach (var permission in Permissions.All)
            if (await directory.Allows(matches[0], permission, ct)) grants.Add(permission);
        return new(tokenUser, actor, position, matches[0].IsDelegate, false, true, grants);
    }
}
