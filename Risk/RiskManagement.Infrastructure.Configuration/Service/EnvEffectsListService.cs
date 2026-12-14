using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvEffectsListAgg;
using RiskManagement.Domain.EnvEffectsListAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvEffectsListService(RiskManagementQueryContext context) : IEnvEffectsListService
{
    public async Task<bool> IsValidAsync(EnvEffectsList item)
    {
        if (item.TableValueFkey == null && item.EnvFeatureAndEffectsDtlFkey == null && item.Type == null) return false;
        if (item.EnvFeatureAndEffectsDtlFkey != null && !await context.Set<Domain.EnvFeatureAndEffectsDtlAgg.EnvFeatureAndEffectsDtl>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvFeatureAndEffectsDtlFkey)) return false;
        return true;
    }
}
