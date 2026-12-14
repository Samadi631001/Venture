namespace RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg.Service;
public interface IEnvFeatureAndEffectsDtlService
{
    Task<bool> IsValidAsync(EnvFeatureAndEffectsDtl item);
}
