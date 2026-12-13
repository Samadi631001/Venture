namespace RiskManagement;

public record UserViewHelper(Guid Guid, string Fullname, string UserName, Guid UnitGuid);
public record PositionHelper(Guid Guid, string Title);

// Display data only. Permissions come from the verified acting position.
public interface IOrganizationDirectory
{
    Task<UserViewHelper[]> GetUsersByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    Task<PositionHelper[]> GetPositionsByGuidsAsync(IEnumerable<Guid> ids, CancellationToken ct);
}
