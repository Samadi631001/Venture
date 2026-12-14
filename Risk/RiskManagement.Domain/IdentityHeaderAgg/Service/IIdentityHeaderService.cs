namespace RiskManagement.Domain.IdentityHeaderAgg.Service;
public interface IIdentityHeaderService
{
    Task<bool> IsValidAsync(IdentityHeader item);
}
