using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VenturePositiveAgg;
using RiskManagement.Domain.VenturePositiveAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VenturePositiveService(RiskManagementQueryContext context) : IVenturePositiveService
{
    public async Task<bool> IsValidAsync(VenturePositive item)
    {
        if (item.VentureFkey is null) return false;
        if (item.Desc?.Length > 1000) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureFkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureFkey)) return false;
        if (item.PositiveRiskTypeInsideId != null && !await context.Set<Domain.RiskTypeInsideAgg.RiskTypeInside>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.PositiveRiskTypeInsideId)) return false;
        return true;
    }
}
