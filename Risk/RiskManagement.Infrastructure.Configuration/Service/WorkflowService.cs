using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Domain.WorkflowAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class WorkflowService(RiskManagementQueryContext context, IOrganizationDirectory directory) : IWorkflowService
{
    public async Task<bool> IsValidAsync(Workflow item)
    {
        if (item.Comment?.Length > 500) return false;
        if (item.ReceiverPositionGuid == Guid.Empty) return false;
        if ((await directory.GetPositionsByGuidsAsync([item.ReceiverPositionGuid], default)).Length != 1) return false;
        if (item.TblFormsFkey != null && !await context.Set<Domain.FormDefinitionAgg.FormDefinition>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblFormsFkey)) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        return true;
    }
}
