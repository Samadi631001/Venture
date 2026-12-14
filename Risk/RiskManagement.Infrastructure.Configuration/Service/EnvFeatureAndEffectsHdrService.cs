using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvFeatureAndEffectsHdrService(IUserManagement users) : IEnvFeatureAndEffectsHdrService
{
    public async Task<bool> IsValidAsync(EnvFeatureAndEffectsHdr item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.FormNumber?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
