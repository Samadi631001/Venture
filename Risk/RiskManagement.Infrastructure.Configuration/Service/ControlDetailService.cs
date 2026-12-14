using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ControlDetailAgg;
using RiskManagement.Domain.ControlDetailAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ControlDetailService(RiskManagementQueryContext context, IOrganizationDirectory directory) : IControlDetailService
{
    public async Task<bool> IsValidAsync(ControlDetail item)
    {
        if (string.IsNullOrWhiteSpace(item.Desc) || string.CompareOrdinal(item.StartDate, item.EndDate) > 0 && item.EndDate != null) return false;
        if (item.ControlHdrFkey is null) return false;
        if (item.StartDate?.Length > 10) return false;
        if (item.EndDate?.Length > 10) return false;
        if (item.Desc?.Length > 300) return false;
        if (item.Manabe?.Length > 1000) return false;
        if (item.ExecutorPositionGuid is Guid executor && (await directory.GetPositionsByGuidsAsync([executor], default)).Length != 1) return false;
        if (item.ControlHdrFkey != null && !await context.Set<Domain.ControlHeaderAgg.ControlHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ControlHdrFkey)) return false;
        return !await context.ControlDetailRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.Desc == item.Desc);
    }
}
