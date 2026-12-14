using RiskManagement.Domain.ApproachAgg;
namespace RiskManagement.Domain.RiskSeverityAgg.Service;

public class RiskSeverityService(IApproachRepository approachRepository, IRiskSeverityRepository riskSeverityRepository) : IRiskSeverityService
{
    public async Task<bool> IsValidAsync(RiskSeverity item, int exceptId = 0)
    {
        if (item.Description?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        if (string.IsNullOrWhiteSpace(item.Abbreviation) || item.Abbreviation.Length > 2 || item.ApproachId == null) return false;
        if (item.ApproachId != null && !await approachRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ApproachId)) return false;
        return !await riskSeverityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id != exceptId && x.Abbreviation == item.Abbreviation);
    }
}
