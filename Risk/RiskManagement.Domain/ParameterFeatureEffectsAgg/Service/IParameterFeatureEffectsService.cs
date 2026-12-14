namespace RiskManagement.Domain.ParameterFeatureEffectsAgg.Service;
public interface IParameterFeatureEffectsService
{
    Task<bool> IsValidAsync(ParameterFeatureEffects item);
}
