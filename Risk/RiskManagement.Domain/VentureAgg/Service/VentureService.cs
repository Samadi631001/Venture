using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VentureResponseAgg;
namespace RiskManagement.Domain.VentureAgg.Service;

public class VentureService(IInternalRiskTypeRepository internalRiskTypeRepository, IProcessStepRepository processStepRepository, IProcessPeriodRepository processPeriodRepository, IImpactRepository impactRepository, IVenturePeriodRepository venturePeriodRepository, IVentureResponseRepository ventureResponseRepository, IUserManagement users) : IVentureService
{
    public async Task<bool> IsValidAsync(Venture item)
    {
        if (item.FormNumber?.Length > 10) return false;
        if (item.Description?.Length > 2000) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.DateWrite?.Length > 10) return false;
        if (item.ManageChangeNo?.Length > 11) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.InternalRiskTypeId == null && string.IsNullOrWhiteSpace(item.FormNumber) && item.VentureType == null && string.IsNullOrWhiteSpace(item.Description) && item.VentureIdentity == null && string.IsNullOrWhiteSpace(item.CreationDate) && string.IsNullOrWhiteSpace(item.DateWrite) && item.ProcessStepId == null && item.ProcessPeriodId == null && item.ImpactId == null && item.SendType == null && item.PeriodId == null && item.VentureResponseId == null && item.TopReport == null && string.IsNullOrWhiteSpace(item.ManageChangeNo) && item.UnitGuid == null) return false;
        if (item.InternalRiskTypeId != null && !await internalRiskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.InternalRiskTypeId)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        if (item.ImpactId != null && !await impactRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactId)) return false;
        if (item.PeriodId != null && !await venturePeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.PeriodId)) return false;
        if (item.VentureResponseId != null && !await ventureResponseRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureResponseId)) return false;
        return true;
    }
}
