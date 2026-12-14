namespace RiskManagement.Domain.IdentityComManageAgg.Service;
public interface IIdentityComManageService
{
    Task<bool> IsValidAsync(IdentityComManage item);
}
