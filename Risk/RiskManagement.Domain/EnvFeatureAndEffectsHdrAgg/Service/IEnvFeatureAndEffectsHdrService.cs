namespace RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg.Service;
public interface IEnvFeatureAndEffectsHdrService
{
    Task<bool> IsValidAsync(EnvFeatureAndEffectsHdr item);
}
