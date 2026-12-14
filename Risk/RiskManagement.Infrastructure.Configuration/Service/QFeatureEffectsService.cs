using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.QFeatureEffectsAgg;
using RiskManagement.Domain.QFeatureEffectsAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class QFeatureEffectsService(RiskManagementQueryContext context) : IQFeatureEffectsService
{
    public async Task<bool> IsValidAsync(QFeatureEffects item)
    {
        if (item.ParameterFeatureEffectsGuid?.Length > 50) return false;
        if (item.ParameterFeatureEffectsId == null && item.ParameterQtyFeatureEffectsId == null && item.EnvFeatureAndEffectsDtlId == null && item.Amount == null && string.IsNullOrWhiteSpace(item.ParameterFeatureEffectsGuid)) return false;
        if (item.ParameterFeatureEffectsId != null && !await context.Set<Domain.ParameterFeatureEffectsAgg.ParameterFeatureEffects>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ParameterFeatureEffectsId)) return false;
        if (item.EnvFeatureAndEffectsDtlId != null && !await context.Set<Domain.EnvFeatureAndEffectsDtlAgg.EnvFeatureAndEffectsDtl>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvFeatureAndEffectsDtlId)) return false;
        return true;
    }
}
