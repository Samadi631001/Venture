namespace RiskManagement.Domain.VentureResponsibilityAgg.Service;

public class VentureResponsibilityService(IVentureResponsibilityRepository ventureResponsibilityRepository) : IVentureResponsibilityService
{
    public async Task<bool> IsValidAsync(VentureResponsibility item, int exceptId = 0)
    {
        return !await ventureResponsibilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id != exceptId);
    }
}
