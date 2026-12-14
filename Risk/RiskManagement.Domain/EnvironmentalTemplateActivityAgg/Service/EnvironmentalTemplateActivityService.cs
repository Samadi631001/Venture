using RiskManagement.Domain.EnvironmentalActivityAgg;
using RiskManagement.Domain.EnvironmentalTemplateUnitAgg;
namespace RiskManagement.Domain.EnvironmentalTemplateActivityAgg.Service;

public class EnvironmentalTemplateActivityService(IEnvironmentalActivityRepository environmentalActivityRepository, IEnvironmentalTemplateUnitRepository environmentalTemplateUnitRepository, IUserManagement users) : IEnvironmentalTemplateActivityService
{
    public async Task<bool> IsValidAsync(EnvironmentalTemplateActivity item)
    {
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.EnvironmentalActivityId == null && item.EnvironmentalTemplateUnitId == null && item.UnitGuid == null) return false;
        if (item.EnvironmentalActivityId != null && !await environmentalActivityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalActivityId)) return false;
        if (item.EnvironmentalTemplateUnitId != null && !await environmentalTemplateUnitRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalTemplateUnitId)) return false;
        return true;
    }
}
