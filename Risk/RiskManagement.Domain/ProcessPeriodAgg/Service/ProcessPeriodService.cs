using RiskManagement.Domain.FormDefinitionAgg;
namespace RiskManagement.Domain.ProcessPeriodAgg.Service;

public class ProcessPeriodService(IFormDefinitionRepository formDefinitionRepository) : IProcessPeriodService
{
    public async Task<bool> IsValidAsync(ProcessPeriod item)
    {
        if (item.Description?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        if (item.FormDefinitionId != null && !await formDefinitionRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FormDefinitionId)) return false;
        return true;
    }
}
