using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvTemplateActivityAgg;
using RiskManagement.Domain.EnvTemplateActivityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvTemplateActivityService(RiskManagementQueryContext context, IUserManagement users) : IEnvTemplateActivityService
{
    public async Task<bool> IsValidAsync(EnvTemplateActivity item)
    {
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.EnvActivityFkey == null && item.EnvTemplateOfficeFkey == null && item.UnitGuid == null) return false;
        if (item.EnvActivityFkey != null && !await context.Set<Domain.EnvActivityAgg.EnvActivity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvActivityFkey)) return false;
        if (item.EnvTemplateOfficeFkey != null && !await context.Set<Domain.EnvTemplateOfficeAgg.EnvTemplateOffice>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvTemplateOfficeFkey)) return false;
        return true;
    }
}
