namespace RiskManagement.Domain.IdentityComControlAgg.Service;
public interface IIdentityComControlService
{
    Task<bool> IsValidAsync(IdentityComControl item);
}
