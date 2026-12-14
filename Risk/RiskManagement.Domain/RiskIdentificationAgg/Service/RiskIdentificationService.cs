using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
namespace RiskManagement.Domain.RiskIdentificationAgg.Service;

public class RiskIdentificationService(IRiskDetailRepository riskDetailRepository, IRiskHeaderRepository riskHeaderRepository, IInternalRiskTypeRepository internalRiskTypeRepository) : IRiskIdentificationService
{
    public async Task<bool> IsValidAsync(RiskIdentification item)
    {
        if (item.RiskHeaderId is null) return false;
        if (item.Comment?.Length > 1000) return false;
        if (item.TimeRisk?.Length > 50) return false;
        if (item.Identity?.Length > 50) return false;
        if (item.Date?.Length > 10) return false;
        if (item.InternalRiskTypeIds?.Length > 100) return false;
        if (item.InternalRiskApproachIds?.Length > 100) return false;
        if (item.RiskDetailId != null && !await riskDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDetailId)) return false;
        if (item.RiskHeaderId != null && !await riskHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHeaderId)) return false;
        if (item.InternalRiskTypeId != null && !await internalRiskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.InternalRiskTypeId)) return false;
        return true;
    }
}
