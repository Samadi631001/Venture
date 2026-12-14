using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.ProcessStepAgg;
namespace RiskManagement.Domain.WorkflowAgg.Service;

public class WorkflowService(IFormDefinitionRepository formDefinitionRepository, IProcessStepRepository processStepRepository, IOrganizationDirectory directory) : IWorkflowService
{
    public async Task<bool> IsValidAsync(Workflow item)
    {
        if (item.Comment?.Length > 500) return false;
        if (item.ReceiverPositionGuid == Guid.Empty) return false;
        if ((await directory.GetPositionsByGuidsAsync([item.ReceiverPositionGuid], default)).Length != 1) return false;
        if (item.FormDefinitionId != null && !await formDefinitionRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FormDefinitionId)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        return true;
    }
}
