using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureRelationAgg;
using RiskManagement.Domain.VentureRelationAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureRelationService(IUserManagement users) : IVentureRelationService
{
    public async Task<bool> IsValidAsync(VentureRelation item)
    {
        if (item.VRName?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.VRName)) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
