namespace RiskManagement.Domain.EnvironmentalAspectAgg.Service;

public class EnvironmentalAspectService(IEnvironmentalAspectRepository environmentalAspectRepository) : IEnvironmentalAspectService
{
    public async Task<bool> IsValidAsync(EnvironmentalAspect item, int exceptId = 0)
    {
        if (item.Description?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        return !await environmentalAspectRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.Description == item.Description && x.ProcessType == item.ProcessType);
    }
}
