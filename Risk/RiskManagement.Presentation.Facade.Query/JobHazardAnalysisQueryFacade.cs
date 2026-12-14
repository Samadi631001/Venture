using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardAnalysisQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardAnalysisQueryFacade
{
    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    public Task<Result<List<JobHazardAnalysisListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardAnalysisListDto>>>();

    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    public Task<Result<JobHazardAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    public Task<Result<List<JobHazardAnalysisComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardAnalysisComboDto>>>();

}
