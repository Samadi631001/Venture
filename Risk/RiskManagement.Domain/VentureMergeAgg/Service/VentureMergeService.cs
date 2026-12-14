using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.ProcessStepAgg;
namespace RiskManagement.Domain.VentureMergeAgg.Service;

public class VentureMergeService(IVentureRepository ventureRepository, IProcessStepRepository processStepRepository) : IVentureMergeService
{
    public async Task<bool> IsValidAsync(VentureMerge item)
    {
        if (item.VentureId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.RelatedId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RelatedId)) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.LastProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.LastProcessStepId)) return false;
        return true;
    }
}
