using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskActionsAgg;
using RiskManagement.Domain.RiskActionsAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskActionsService(RiskManagementQueryContext context) : IRiskActionsService
{
    public async Task<bool> IsValidAsync(RiskActions item)
    {
        if (item.Desc?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (item.RiskDtlFkey != null && !await context.Set<Domain.RiskDetailAgg.RiskDetail>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDtlFkey)) return false;
        return true;
    }
}
