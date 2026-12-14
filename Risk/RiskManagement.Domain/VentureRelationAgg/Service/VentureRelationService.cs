namespace RiskManagement.Domain.VentureRelationAgg.Service;

public class VentureRelationService(IUserManagement users) : IVentureRelationService
{
    public async Task<bool> IsValidAsync(VentureRelation item)
    {
        if (item.RelationName?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.RelationName)) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
