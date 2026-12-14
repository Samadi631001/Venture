using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ApproachAgg;
using RiskManagement.Domain.ApproachAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ApproachService(RiskManagementQueryContext context) : IApproachService
{
    public async Task<bool> IsValidAsync(Approach item)
    {
        if (item.Desc?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        return !await context.ApproachRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.Desc == item.Desc && x.PType == item.PType);
    }
}
