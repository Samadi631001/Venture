using Epc.Domain;
namespace RiskManagement.Domain.WorkflowAgg;
public interface IWorkflowRepository : IRepository<int, Workflow> {
    Task<DocumentFlow?> GetFlowAsync(string kind, Guid guid);
    Task<bool> PrepareStepAsync(DocumentFlow flow, Workflow step);
    Task<bool> MarkReadAsync(Guid guid, long revision, Guid receiver, string date, string time);
}
