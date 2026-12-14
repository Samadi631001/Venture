using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvFeatureAgg;
using RiskManagement.Domain.EnvFeatureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvFeatureService(RiskManagementQueryContext context) : IEnvFeatureService
{
    public async Task<bool> IsValidAsync(EnvFeature item)
    {
        if (item.Desc?.Length > 150) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        return !await context.EnvFeatureRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.Desc == item.Desc && x.PType == item.PType);
    }
}
