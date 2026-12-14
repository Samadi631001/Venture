using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Workflow;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Workflow;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class WorkflowQueryFacade(IQueryBusAsync queryBusAsync) : IWorkflowQueryFacade
{
    [RequirePermission(Permissions.WorkflowRead)]
    public Task<Result<List<WorkflowListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<WorkflowListDto>>>();

    [RequirePermission(Permissions.WorkflowRead)]
    public Task<Result<WorkflowDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<WorkflowDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.WorkflowRead)]
    public Task<Result<List<WorkflowComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<WorkflowComboDto>>>();


    [RequirePermission(Permissions.WorkflowRead)]
    public Task<Result<WorkflowStatusDto>> Status(WorkflowStatusQuery query) =>
        queryBusAsync.Dispatch<Result<WorkflowStatusDto>, WorkflowStatusQuery>(query);
}
