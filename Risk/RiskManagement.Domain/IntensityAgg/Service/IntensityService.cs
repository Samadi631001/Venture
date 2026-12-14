using RiskManagement.Domain.VentureColumnAgg;
namespace RiskManagement.Domain.IntensityAgg.Service;

public class IntensityService(IVentureColumnRepository ventureColumnRepository) : IIntensityService
{
    public async Task<bool> IsValidAsync(Intensity item)
    {
        if (item.IntensityTitle?.Length > 20) return false;
        if (item.IntensityRange?.Length > 50) return false;
        if (item.IntensityFactor == null && string.IsNullOrWhiteSpace(item.IntensityTitle) && string.IsNullOrWhiteSpace(item.IntensityRange) && item.VentureColumnId == null && item.VentureType == null) return false;
        if (item.VentureColumnId != null && !await ventureColumnRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnId)) return false;
        return true;
    }
}
