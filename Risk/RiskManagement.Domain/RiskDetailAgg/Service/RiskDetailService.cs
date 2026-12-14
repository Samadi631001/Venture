using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskTypeAgg;
using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
namespace RiskManagement.Domain.RiskDetailAgg.Service;

public class RiskDetailService(IRiskHeaderRepository riskHeaderRepository, IRiskTypeRepository riskTypeRepository, IConsequenceRepository consequenceRepository, IProbabilityRepository probabilityRepository) : IRiskDetailService
{
    public async Task<bool> IsValidAsync(RiskDetail item)
    {
        if (item.RiskHeaderId is null) return false;
        if (item.Description?.Length > 200) return false;
        if (item.ApproachIds?.Length > 100) return false;
        if (item.RiskHeaderId != null && !await riskHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHeaderId)) return false;
        if (item.RiskTypeId != null && !await riskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeId)) return false;
        if (item.ConsequenceId != null && !await consequenceRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceId)) return false;
        if (item.ProbabilityId != null && !await probabilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityId)) return false;
        return true;
    }
}
