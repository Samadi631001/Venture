using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskRecordAgg;
namespace RiskManagement.Domain.RiskControlAgg.Service;

public class RiskControlService(IRiskAnalysisRepository riskAnalysisRepository, IRiskRecordRepository riskRecordRepository) : IRiskControlService
{
    public async Task<bool> IsValidAsync(RiskControl item)
    {
        if (item.ProcessType == null && string.IsNullOrWhiteSpace(item.Comment) && item.MasterId == null && item.RiskAnalysisId == null && item.RiskRecordId == null) return false;
        if (item.RiskAnalysisId != null && !await riskAnalysisRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskAnalysisId)) return false;
        if (item.RiskRecordId != null && !await riskRecordRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskRecordId)) return false;
        return true;
    }
}
