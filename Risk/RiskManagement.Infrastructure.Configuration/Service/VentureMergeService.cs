using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureMergeAgg;
using RiskManagement.Domain.VentureMergeAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureMergeService(RiskManagementQueryContext context) : IVentureMergeService
{
    public async Task<bool> IsValidAsync(VentureMerge item)
    {
        if (item.VentureFkey is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.Fkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.Fkey)) return false;
        if (item.VentureFkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureFkey)) return false;
        if (item.LastFlwProcBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.LastFlwProcBoxFkey)) return false;
        return true;
    }
}
