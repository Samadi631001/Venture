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
    public async Task<Result<List<WorkflowListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<WorkflowListDto>>>();

    [RequirePermission(Permissions.WorkflowRead)]
    public async Task<Result<WorkflowDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<WorkflowDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.WorkflowRead)]
    public async Task<Result<List<WorkflowComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<WorkflowComboDto>>>();


    [RequirePermission(Permissions.WorkflowRead)]
    public async Task<Result<WorkflowStatusDto>> Status(WorkflowStatusQuery query) =>
        await queryBusAsync.Dispatch<Result<WorkflowStatusDto>, WorkflowStatusQuery>(query);
}
