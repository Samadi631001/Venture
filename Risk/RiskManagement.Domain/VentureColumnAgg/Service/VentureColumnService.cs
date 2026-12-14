using RiskManagement.Domain.FormDefinitionAgg;
namespace RiskManagement.Domain.VentureColumnAgg.Service;

public class VentureColumnService(IFormDefinitionRepository formDefinitionRepository) : IVentureColumnService
{
    public async Task<bool> IsValidAsync(VentureColumn item)
    {
        if (item.Title?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.Title)) return false;
        if (item.FormDefinitionId != null && !await formDefinitionRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FormDefinitionId)) return false;
        return true;
    }
}
