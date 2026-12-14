using RiskManagement.Domain.RiskRecordAgg;
using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
namespace RiskManagement.Domain.RiskAnalysisAgg.Service;

public class RiskAnalysisService(IRiskRecordRepository riskRecordRepository, IConsequenceRepository consequenceRepository, IProbabilityRepository probabilityRepository, IProcessStepRepository processStepRepository, IProcessPeriodRepository processPeriodRepository) : IRiskAnalysisService
{
    public async Task<bool> IsValidAsync(RiskAnalysis item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.Number?.Length > 10) return false;
        if (item.RiskRecordId is null) return false;
        if (item.ApproachIds?.Length > 100) return false;
        if (item.RiskRecordId != null && !await riskRecordRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskRecordId)) return false;
        if (item.ConsequenceId != null && !await consequenceRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceId)) return false;
        if (item.ProbabilityId != null && !await probabilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityId)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        return true;
    }
}
