using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureControlStatusAgg;
using RiskManagement.Domain.VentureControlTypeAgg;
using RiskManagement.Domain.FormDefinitionAgg;
namespace RiskManagement.Domain.VentureControlAgg.Service;

public class VentureControlService(IVentureRepository ventureRepository, IVentureControlStatusRepository ventureControlStatusRepository, IVentureControlTypeRepository ventureControlTypeRepository, IFormDefinitionRepository formDefinitionRepository, IUserManagement users) : IVentureControlService
{
    public async Task<bool> IsValidAsync(VentureControl item)
    {
        if (item.VentureId is null) return false;
        if (item.Description?.Length > 200) return false;
        if (item.Comment?.Length > 2000) return false;
        if (item.Number?.Length > 20) return false;
        if (item.ControlStatusDescription?.Length > 300) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureRelationList?.Length > 300) return false;
        if (item.ActionDate?.Length > 10) return false;
        if (item.LeadUnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.VentureControlStatusId != null && !await ventureControlStatusRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureControlStatusId)) return false;
        if (item.VentureControlTypeId != null && !await ventureControlTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureControlTypeId)) return false;
        if (item.FormDefinitionId != null && !await formDefinitionRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FormDefinitionId)) return false;
        return true;
    }
}
