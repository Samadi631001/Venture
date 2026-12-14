using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvTemplateFeatureAgg;
using RiskManagement.Domain.EnvTemplateFeatureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvTemplateFeatureService(RiskManagementQueryContext context) : IEnvTemplateFeatureService
{
    public async Task<bool> IsValidAsync(EnvTemplateFeature item)
    {
        if (item.TableFkey == null && item.EnvTemplateActivityFkey == null && item.PType == null) return false;
        if (item.EnvTemplateActivityFkey != null && !await context.Set<Domain.EnvTemplateActivityAgg.EnvTemplateActivity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvTemplateActivityFkey)) return false;
        return true;
    }
}
