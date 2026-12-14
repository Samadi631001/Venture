using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskHeaderAgg;
namespace RiskManagement.Domain.ControlHeaderAgg.Service;

public class ControlHeaderService(IProcessStepRepository processStepRepository, IProcessPeriodRepository processPeriodRepository, IRiskDetailRepository riskDetailRepository, IRiskHeaderRepository riskHeaderRepository, IControlHeaderRepository controlHeaderRepository) : IControlHeaderService
{
    public async Task<bool> IsValidAsync(ControlHeader item, int exceptId = 0)
    {
        if (item.RiskDetailId == null) return false;
        if (item.Date?.Length > 10) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        if (item.RiskDetailId != null && !await riskDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDetailId)) return false;
        if (item.RiskHeaderId != null && !await riskHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHeaderId)) return false;
        return !await controlHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.RiskDetailId == item.RiskDetailId);
    }
}
