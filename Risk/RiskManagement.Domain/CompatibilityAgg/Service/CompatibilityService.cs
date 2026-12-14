using RiskManagement.Domain.VentureColumnAgg;
namespace RiskManagement.Domain.CompatibilityAgg.Service;

public class CompatibilityService(IVentureColumnRepository ventureColumnRepository) : ICompatibilityService
{
    public async Task<bool> IsValidAsync(Compatibility item)
    {
        if (item.CompatibilityDescription?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.CompatibilityDescription)) return false;
        if (item.VentureColumnId != null && !await ventureColumnRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnId)) return false;
        return true;
    }
}
