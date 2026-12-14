using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvTemplateOfficeAgg;
using RiskManagement.Domain.EnvTemplateOfficeAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvTemplateOfficeService(IUserManagement users) : IEnvTemplateOfficeService
{
    public async Task<bool> IsValidAsync(EnvTemplateOffice item)
    {
        if (item.UnitGuid is null) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
