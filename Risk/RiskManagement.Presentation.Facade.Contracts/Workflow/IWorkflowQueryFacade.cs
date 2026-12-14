using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Workflow;
namespace RiskManagement.Presentation.Facade.Contracts.Workflow;
public interface IWorkflowQueryFacade
{
    Task<Result<List<WorkflowListDto>>> List();
    Task<Result<WorkflowDetailDto>> GetDetails(Guid guid);
    Task<Result<List<WorkflowComboDto>>> GetForCombo();
    Task<Result<WorkflowStatusDto>> Status(WorkflowStatusQuery query);
}
