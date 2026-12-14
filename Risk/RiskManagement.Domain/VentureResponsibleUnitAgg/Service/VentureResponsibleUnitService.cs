using RiskManagement.Domain.VentureResponsibilityAgg;
namespace RiskManagement.Domain.VentureResponsibleUnitAgg.Service;

public class VentureResponsibleUnitService(IVentureResponsibilityRepository ventureResponsibilityRepository, IVentureResponsibleUnitRepository ventureResponsibleUnitRepository, IUserManagement users) : IVentureResponsibleUnitService
{
    public async Task<bool> IsValidAsync(VentureResponsibleUnit item, int exceptId = 0)
    {
        if (item.VentureResponsibilityId is null) return false;
        if (item.UnitGuid is null) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.VentureResponsibilityId != null && !await ventureResponsibilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureResponsibilityId)) return false;
        return !await ventureResponsibleUnitRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id != exceptId && x.VentureResponsibilityId == item.VentureResponsibilityId && x.UnitGuid == item.UnitGuid);
    }
}
