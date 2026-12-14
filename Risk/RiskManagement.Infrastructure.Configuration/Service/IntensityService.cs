using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.IntensityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class IntensityService(RiskManagementQueryContext context) : IIntensityService
{
    public async Task<bool> IsValidAsync(Intensity item)
    {
        if (item.IntensityTitle?.Length > 20) return false;
        if (item.IntensityRange?.Length > 50) return false;
        if (item.IntensityFactor == null && string.IsNullOrWhiteSpace(item.IntensityTitle) && string.IsNullOrWhiteSpace(item.IntensityRange) && item.VentureColumnNameId == null && item.VentureType == null) return false;
        if (item.VentureColumnNameId != null && !await context.Set<Domain.VentureColumnNameAgg.VentureColumnName>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnNameId)) return false;
        return true;
    }
}
