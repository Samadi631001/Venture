namespace RiskManagement.Domain.EnvEffectsListAgg.Service;
public interface IEnvEffectsListService
{
    Task<bool> IsValidAsync(EnvEffectsList item);
}
