namespace RiskManagement.Domain.QFeatureEffectsAgg.Service;
public interface IQFeatureEffectsService
{
    Task<bool> IsValidAsync(QFeatureEffects item);
}
