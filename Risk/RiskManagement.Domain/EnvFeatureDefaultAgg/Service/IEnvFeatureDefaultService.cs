namespace RiskManagement.Domain.EnvFeatureDefaultAgg.Service;
public interface IEnvFeatureDefaultService
{
    Task<bool> IsValidAsync(EnvFeatureDefault item);
}
