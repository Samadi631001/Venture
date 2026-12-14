namespace RiskManagement.Domain.EnvironmentalActivityAgg.Service;

public class EnvironmentalActivityService(IEnvironmentalActivityRepository environmentalActivityRepository) : IEnvironmentalActivityService
{
    public async Task<bool> IsValidAsync(EnvironmentalActivity item, int exceptId = 0)
    {
        if (item.Description?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        return !await environmentalActivityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.Description == item.Description && x.ProcessType == item.ProcessType);
    }
}
