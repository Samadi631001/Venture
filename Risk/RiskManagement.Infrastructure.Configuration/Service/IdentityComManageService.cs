using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.IdentityComManageAgg;
using RiskManagement.Domain.IdentityComManageAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class IdentityComManageService(RiskManagementQueryContext context) : IIdentityComManageService
{
    public async Task<bool> IsValidAsync(IdentityComManage item)
    {
        if (item.Desc?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (item.IdentityHdrFkey is null) return false;
        if (item.IdentityHdrFkey != null && !await context.Set<Domain.IdentityHeaderAgg.IdentityHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IdentityHdrFkey)) return false;
        return true;
    }
}
