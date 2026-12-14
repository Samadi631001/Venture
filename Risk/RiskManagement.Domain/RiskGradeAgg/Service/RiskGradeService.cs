using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskSeverityAgg;
using RiskManagement.Domain.ConsequenceAgg;
namespace RiskManagement.Domain.RiskGradeAgg.Service;

public class RiskGradeService(IProbabilityRepository probabilityRepository, IRiskSeverityRepository riskSeverityRepository, IConsequenceRepository consequenceRepository, IRiskGradeRepository riskGradeRepository) : IRiskGradeService
{
    public async Task<bool> IsValidAsync(RiskGrade item, int exceptId = 0)
    {
        if (item.ProbabilityId is null) return false;
        if (item.RiskSeverityId is null) return false;
        if (item.ConsequenceId is null) return false;
        if (item.ProbabilityId != null && !await probabilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityId)) return false;
        if (item.RiskSeverityId != null && !await riskSeverityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskSeverityId)) return false;
        if (item.ConsequenceId != null && !await consequenceRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceId)) return false;
        return !await riskGradeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id != exceptId && x.ProbabilityId == item.ProbabilityId && x.ConsequenceId == item.ConsequenceId);
    }
}
