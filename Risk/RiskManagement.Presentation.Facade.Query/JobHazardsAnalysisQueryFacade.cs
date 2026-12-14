using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAnalysis;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardsAnalysisQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardsAnalysisQueryFacade
{
    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    public Task<Result<List<JobHazardsAnalysisListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsAnalysisListDto>>>();

    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    public Task<Result<JobHazardsAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardsAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    public Task<Result<List<JobHazardsAnalysisComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsAnalysisComboDto>>>();

}
