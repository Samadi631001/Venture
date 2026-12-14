using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureAgentAgg;
using RiskManagement.Domain.VentureAgentAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureAgentService(RiskManagementQueryContext context) : IVentureAgentService
{
    public async Task<bool> IsValidAsync(VentureAgent item)
    {
        if (item.Desc?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (item.VentureFkey is null) return false;
        if (item.VentureFkey != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureFkey)) return false;
        if (item.AgentRiskTypeInsideId != null && !await context.Set<Domain.RiskTypeInsideAgg.RiskTypeInside>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.AgentRiskTypeInsideId)) return false;
        return true;
    }
}
