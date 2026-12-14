using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.IdentityComControlAgg;
using RiskManagement.Domain.IdentityComControlAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class IdentityComControlService(RiskManagementQueryContext context) : IIdentityComControlService
{
    public async Task<bool> IsValidAsync(IdentityComControl item)
    {
        if (item.Desc?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (item.IdentityHdrFkey is null) return false;
        if (item.IdentityHdrFkey != null && !await context.Set<Domain.IdentityHeaderAgg.IdentityHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IdentityHdrFkey)) return false;
        return true;
    }
}
