using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureService(RiskManagementQueryContext context, IUserManagement users) : IVentureService
{
    public async Task<bool> IsValidAsync(Venture item)
    {
        if (item.FormNumber?.Length > 10) return false;
        if (item.Descript?.Length > 2000) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.DateWrite?.Length > 10) return false;
        if (item.ManageChangeNo?.Length > 11) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.RiskTypeInsideFkey == null && string.IsNullOrWhiteSpace(item.FormNumber) && item.Vtype == null && string.IsNullOrWhiteSpace(item.Descript) && item.VentureIdentity == null && string.IsNullOrWhiteSpace(item.CreationDate) && string.IsNullOrWhiteSpace(item.DateWrite) && item.FlwProcessBoxFkey == null && item.ProcessDorehHdrFkey == null && item.ImpactFkey == null && item.TypeSend == null && item.PeriodFkey == null && item.VentureResponseFkey == null && item.TopReport == null && string.IsNullOrWhiteSpace(item.ManageChangeNo) && item.UnitGuid == null) return false;
        if (item.RiskTypeInsideFkey != null && !await context.Set<Domain.RiskTypeInsideAgg.RiskTypeInside>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeInsideFkey)) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        if (item.ProcessDorehHdrFkey != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrFkey)) return false;
        if (item.ImpactFkey != null && !await context.Set<Domain.ImpactAgg.Impact>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactFkey)) return false;
        if (item.PeriodFkey != null && !await context.Set<Domain.VenturePeriodAgg.VenturePeriod>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.PeriodFkey)) return false;
        if (item.VentureResponseFkey != null && !await context.Set<Domain.VentureResponseAgg.VentureResponse>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureResponseFkey)) return false;
        return true;
    }
}
