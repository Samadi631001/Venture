using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsPeriod;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardsPeriodQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardsPeriodQueryFacade
{
    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    public Task<Result<List<JobHazardsPeriodListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsPeriodListDto>>>();

    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    public Task<Result<JobHazardsPeriodDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardsPeriodDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    public Task<Result<List<JobHazardsPeriodComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardsPeriodComboDto>>>();

}
