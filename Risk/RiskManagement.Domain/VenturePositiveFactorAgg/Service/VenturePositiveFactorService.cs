using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
namespace RiskManagement.Domain.VenturePositiveFactorAgg.Service;

public class VenturePositiveFactorService(IVentureRepository ventureRepository, IInternalRiskTypeRepository internalRiskTypeRepository) : IVenturePositiveFactorService
{
    public async Task<bool> IsValidAsync(VenturePositiveFactor item)
    {
        if (item.VentureId is null) return false;
        if (item.Description?.Length > 1000) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.PositiveRiskTypeInsideId != null && !await internalRiskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.PositiveRiskTypeInsideId)) return false;
        return true;
    }
}
