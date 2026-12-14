using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvFeatureAndEffectsDtlService(RiskManagementQueryContext context) : IEnvFeatureAndEffectsDtlService
{
    public async Task<bool> IsValidAsync(EnvFeatureAndEffectsDtl item)
    {
        if (item.EnvFeatureAndEffectsHdrFkey is null) return false;
        if (item.DangerType?.Length > 50) return false;
        if (item.EnvFeatureAndEffectsHdrFkey != null && !await context.Set<Domain.EnvFeatureAndEffectsHdrAgg.EnvFeatureAndEffectsHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvFeatureAndEffectsHdrFkey)) return false;
        if (item.EnvActivityFkey != null && !await context.Set<Domain.EnvActivityAgg.EnvActivity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvActivityFkey)) return false;
        return true;
    }
}
