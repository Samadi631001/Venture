using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvActivityAgg;
using RiskManagement.Domain.EnvActivityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvActivityService(RiskManagementQueryContext context) : IEnvActivityService
{
    public async Task<bool> IsValidAsync(EnvActivity item)
    {
        if (item.Desc?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        return !await context.EnvActivityRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.Desc == item.Desc && x.Ptype == item.Ptype);
    }
}
