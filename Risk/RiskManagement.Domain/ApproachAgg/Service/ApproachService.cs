namespace RiskManagement.Domain.ApproachAgg.Service;

public class ApproachService(IApproachRepository approachRepository) : IApproachService
{
    public async Task<bool> IsValidAsync(Approach item, int exceptId = 0)
    {
        if (item.Description?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        return !await approachRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.Description == item.Description && x.ProcessType == item.ProcessType);
    }
}
