using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAgent;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAgent;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardsAgentQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardsAgentQueryFacade
{
    [RequirePermission(Permissions.JobHazardsAgentRead)]
    public Task<Result<List<JobHazardsAgentListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsAgentListDto>>>();

    [RequirePermission(Permissions.JobHazardsAgentRead)]
    public Task<Result<JobHazardsAgentDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardsAgentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardsAgentRead)]
    public Task<Result<List<JobHazardsAgentComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsAgentComboDto>>>();

}
