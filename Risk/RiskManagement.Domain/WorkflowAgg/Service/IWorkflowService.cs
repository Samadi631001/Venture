namespace RiskManagement.Domain.WorkflowAgg.Service;
public interface IWorkflowService
{
    Task<bool> IsValidAsync(Workflow item);
}
