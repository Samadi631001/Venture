using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
namespace RiskManagement.Domain.VentureAgentAgg.Service;

public class VentureAgentService(IVentureRepository ventureRepository, IInternalRiskTypeRepository internalRiskTypeRepository) : IVentureAgentService
{
    public async Task<bool> IsValidAsync(VentureAgent item)
    {
        if (item.Description?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        if (item.VentureId is null) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.AgentRiskTypeInsideId != null && !await internalRiskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.AgentRiskTypeInsideId)) return false;
        return true;
    }
}
