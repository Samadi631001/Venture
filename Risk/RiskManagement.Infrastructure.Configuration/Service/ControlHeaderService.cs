using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.ControlHeaderAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ControlHeaderService(RiskManagementQueryContext context) : IControlHeaderService
{
    public async Task<bool> IsValidAsync(ControlHeader item)
    {
        if (item.RiskDtlFkey == null) return false;
        if (item.Date?.Length > 10) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        if (item.ProcessDorehHdrFkey != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrFkey)) return false;
        if (item.RiskDtlFkey != null && !await context.Set<Domain.RiskDetailAgg.RiskDetail>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskDtlFkey)) return false;
        if (item.RiskHdrFkey != null && !await context.Set<Domain.RiskHeaderAgg.RiskHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHdrFkey)) return false;
        return !await context.ControlHeaderRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.RiskDtlFkey == item.RiskDtlFkey);
    }
}
