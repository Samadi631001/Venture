using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskHeaderAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskHeaderService(RiskManagementQueryContext context, IUserManagement users) : IRiskHeaderService
{
    public async Task<bool> IsValidAsync(RiskHeader item)
    {
        if (item.UnitGuid == null) return false;
        if (item.Date?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        if (item.ProcessDorehHdrFkey != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrFkey)) return false;
        if (item.RiskFormsFkey != null && !await context.Set<Domain.RiskFormAgg.RiskForm>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskFormsFkey)) return false;
        return !await context.RiskHeaderRows.AnyAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != item.Id && x.UnitGuid == item.UnitGuid && x.Date == item.Date);
    }
}
