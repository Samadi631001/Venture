using Epc.Domain;
namespace RiskManagement.Domain.WorkflowAgg;
public interface IWorkflowRepository : IRepository<int, Workflow> {
    Task<bool> MarkReadAsync(Guid guid, long revision, Guid receiver, string date, string time);
}
