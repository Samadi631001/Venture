using RiskManagement.Domain.VentureColumnAgg;
namespace RiskManagement.Domain.VentureProbabilityAgg.Service;

public class VentureProbabilityService(IVentureColumnRepository ventureColumnRepository) : IVentureProbabilityService
{
    public async Task<bool> IsValidAsync(VentureProbability item)
    {
        if (item.ProbabilityDescription?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.ProbabilityDescription)) return false;
        if (item.VentureColumnId != null && !await ventureColumnRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnId)) return false;
        return true;
    }
}
