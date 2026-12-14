using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsHeader;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardsHeaderQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardsHeaderQueryFacade
{
    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    public Task<Result<List<JobHazardsHeaderListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsHeaderListDto>>>();

    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    public Task<Result<JobHazardsHeaderDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardsHeaderDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    public Task<Result<List<JobHazardsHeaderComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsHeaderComboDto>>>();

}
