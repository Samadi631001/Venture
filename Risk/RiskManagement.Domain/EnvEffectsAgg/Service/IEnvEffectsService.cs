namespace RiskManagement.Domain.EnvEffectsAgg.Service;
public interface IEnvEffectsService
{
    Task<bool> IsValidAsync(EnvEffects item);
}
