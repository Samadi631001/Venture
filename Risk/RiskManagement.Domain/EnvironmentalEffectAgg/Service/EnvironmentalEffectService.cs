namespace RiskManagement.Domain.EnvironmentalEffectAgg.Service;

public class EnvironmentalEffectService(IEnvironmentalEffectRepository environmentalEffectRepository) : IEnvironmentalEffectService
{
    public async Task<bool> IsValidAsync(EnvironmentalEffect item, int exceptId = 0)
    {
        if (item.Description?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        return !await environmentalEffectRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.Description == item.Description && x.ProcessType == item.ProcessType);
    }
}
