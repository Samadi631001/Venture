namespace RiskManagement;
public class ActingIdentityResolver(IUserManagement directory)
{
    public async Task<Guid?> Resolve(Guid user, Guid active, Guid actor, Guid position, string permission, CancellationToken ct)
    {
        if (user == Guid.Empty || active == Guid.Empty || actor == Guid.Empty || position == Guid.Empty) return null;
        var rows = await directory.Positions(user,active,ct);
        var matches = rows.Where(x => x.UserGuid == actor && x.PositionGuid == position &&
            (x.IsDelegate ? x.Id > 0 : actor == user)).ToArray();
        return matches.Length == 1 && await directory.Allows(matches[0],permission,ct) ? position : null;
    }
}
