using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvEffectsAgg;
using RiskManagement.Domain.EnvEffectsAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvEffectsService(RiskManagementQueryContext context) : IEnvEffectsService
{
    public async Task<bool> IsValidAsync(EnvEffects item)
    {
        if (item.Desc?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        return !await context.EnvEffectsRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.Desc == item.Desc && x.Ptype == item.Ptype);
    }
}
