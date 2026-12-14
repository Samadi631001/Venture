using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.IdentityHeaderAgg;
using RiskManagement.Domain.IdentityHeaderAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class IdentityHeaderService(RiskManagementQueryContext context) : IIdentityHeaderService
{
    public async Task<bool> IsValidAsync(IdentityHeader item)
    {
        if (item.RiskHdrFkey is null) return false;
        if (item.Comment?.Length > 1000) return false;
        if (item.TimeRisk?.Length > 50) return false;
        if (item.Identity?.Length > 50) return false;
        if (item.Date?.Length > 10) return false;
        if (item.RiskTypeInsideListFkey?.Length > 100) return false;
        if (item.RiskTypeInsideListRoykardFkey?.Length > 100) return false;
        if (item.RiskDtlFkey != null && !await context.Set<Domain.RiskDetailAgg.RiskDetail>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDtlFkey)) return false;
        if (item.RiskHdrFkey != null && !await context.Set<Domain.RiskHeaderAgg.RiskHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHdrFkey)) return false;
        if (item.RiskTypeInsideFkey != null && !await context.Set<Domain.RiskTypeInsideAgg.RiskTypeInside>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeInsideFkey)) return false;
        return true;
    }
}
