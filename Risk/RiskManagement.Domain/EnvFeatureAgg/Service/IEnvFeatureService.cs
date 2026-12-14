namespace RiskManagement.Domain.EnvFeatureAgg.Service;
public interface IEnvFeatureService
{
    Task<bool> IsValidAsync(EnvFeature item);
}
