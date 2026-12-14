namespace RiskManagement.Domain.EnvironmentalEffectAgg.Service;
public interface IEnvironmentalEffectService
{
    Task<bool> IsValidAsync(EnvironmentalEffect item, int exceptId = 0);
}
