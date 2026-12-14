using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskMainAgg;
using RiskManagement.Domain.RiskMainAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskMainService(RiskManagementQueryContext context, IUserManagement users) : IRiskMainService
{
    public async Task<bool> IsValidAsync(RiskMain item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.GroupDesc?.Length > 200) return false;
        if (item.Desc?.Length > 500) return false;
        if (item.Payamad1?.Length > 200) return false;
        if (item.Payamad2?.Length > 200) return false;
        if (item.Payamad3?.Length > 200) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.RiskFormsFkey == null && string.IsNullOrWhiteSpace(item.Date) && item.PType == null && string.IsNullOrWhiteSpace(item.GroupDesc) && string.IsNullOrWhiteSpace(item.Desc) && string.IsNullOrWhiteSpace(item.Payamad1) && string.IsNullOrWhiteSpace(item.Payamad2) && string.IsNullOrWhiteSpace(item.Payamad3) && string.IsNullOrWhiteSpace(item.Comment) && item.TimeRisk == null && item.LocationType == null && item.Identity == null && item.RiskTypeInsideFkey == null && item.RiskTypeFkey == null && item.UnitGuid == null) return false;
        if (item.RiskFormsFkey != null && !await context.Set<Domain.RiskFormAgg.RiskForm>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskFormsFkey)) return false;
        if (item.RiskTypeInsideFkey != null && !await context.Set<Domain.RiskTypeInsideAgg.RiskTypeInside>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeInsideFkey)) return false;
        if (item.RiskTypeFkey != null && !await context.Set<Domain.RiskTypeAgg.RiskType>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeFkey)) return false;
        return true;
    }
}
