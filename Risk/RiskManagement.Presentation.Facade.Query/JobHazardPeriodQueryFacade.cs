using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardPeriodQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardPeriodQueryFacade
{
    [RequirePermission(Permissions.JobHazardPeriodRead)]
    public Task<Result<List<JobHazardPeriodListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardPeriodListDto>>>();

    [RequirePermission(Permissions.JobHazardPeriodRead)]
    public Task<Result<JobHazardPeriodDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardPeriodDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardPeriodRead)]
    public Task<Result<List<JobHazardPeriodComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardPeriodComboDto>>>();

}
