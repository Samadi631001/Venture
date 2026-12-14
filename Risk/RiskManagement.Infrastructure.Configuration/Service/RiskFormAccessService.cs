using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskFormAccessAgg;
using RiskManagement.Domain.RiskFormAccessAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskFormAccessService(RiskManagementQueryContext context) : IRiskFormAccessService
{
    public async Task<bool> IsValidAsync(RiskFormAccess item)
    {
        if (item.RiskFormsFkey is null) return false;
        if (item.RiskFormsFkey != null && !await context.Set<Domain.RiskFormAgg.RiskForm>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskFormsFkey)) return false;
        return !await context.RiskFormAccessRows.AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id != item.Id && x.RiskFormsFkey == item.RiskFormsFkey);
    }
}
