namespace RiskManagement;
public record UnitView(Guid Guid, string Title);
public record IdentityRow(Guid UserGuid, Guid PositionGuid, string Position, string UserName, bool IsDelegate, int Id);
public interface IUserManagement
{
    Task<UnitView[]> Units(CancellationToken ct);
    Task<IdentityRow[]> Positions(Guid user, Guid active, CancellationToken ct);
    Task<bool> Allows(IdentityRow row, string permission, CancellationToken ct);
}
