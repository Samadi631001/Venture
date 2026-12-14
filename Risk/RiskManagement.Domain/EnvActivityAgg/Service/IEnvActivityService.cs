namespace RiskManagement.Domain.EnvActivityAgg.Service;
public interface IEnvActivityService
{
    Task<bool> IsValidAsync(EnvActivity item);
}
