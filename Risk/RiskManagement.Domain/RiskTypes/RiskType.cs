namespace RiskManagement;
public record RiskType(int Id, string Title, long Revision, Guid UnitGuid);
public record UnitView(Guid Guid, string Title);
public record IdentityRow(Guid UserGuid, Guid PositionGuid, string Position, string UserName, bool IsDelegate, int Id);
public interface IUserManagement
{
    Task<UnitView[]> Units(CancellationToken ct);
    Task<IdentityRow[]> Positions(Guid user, Guid active, CancellationToken ct);
    Task<bool> Allows(IdentityRow row, string permission, CancellationToken ct);
}
public interface IRiskTypeRepository
{
    Task<int?> Save(Guid position, RiskType item, CancellationToken ct);
    Task<bool> Remove(Guid position, int id, long revision, CancellationToken ct);
}
