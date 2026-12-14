using RiskManagement.Domain.RiskDetailAgg;
namespace RiskManagement.Domain.RiskMitigationActionAgg.Service;

public class RiskMitigationActionService(IRiskDetailRepository riskDetailRepository) : IRiskMitigationActionService
{
    public async Task<bool> IsValidAsync(RiskMitigationAction item)
    {
        if (item.Description?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        if (item.RiskDetailId != null && !await riskDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDetailId)) return false;
        return true;
    }
}
