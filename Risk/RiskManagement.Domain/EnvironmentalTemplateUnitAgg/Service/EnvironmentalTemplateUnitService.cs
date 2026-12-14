namespace RiskManagement.Domain.EnvironmentalTemplateUnitAgg.Service;

public class EnvironmentalTemplateUnitService(IUserManagement users) : IEnvironmentalTemplateUnitService
{
    public async Task<bool> IsValidAsync(EnvironmentalTemplateUnit item)
    {
        if (item.UnitGuid is null) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
