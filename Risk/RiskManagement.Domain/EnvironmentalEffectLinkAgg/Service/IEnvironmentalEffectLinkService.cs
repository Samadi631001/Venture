namespace RiskManagement.Domain.EnvironmentalEffectLinkAgg.Service;
public interface IEnvironmentalEffectLinkService
{
    Task<bool> IsValidAsync(EnvironmentalEffectLink item);
}
