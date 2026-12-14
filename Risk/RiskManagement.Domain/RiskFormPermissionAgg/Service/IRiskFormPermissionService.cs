namespace RiskManagement.Domain.RiskFormPermissionAgg.Service;
public interface IRiskFormPermissionService
{
    Task<bool> IsValidAsync(RiskFormPermission item, int exceptId = 0);
}
