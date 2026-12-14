using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazard;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazard;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardQueryFacade
{
    [RequirePermission(Permissions.JobHazardRead)]
    public Task<Result<List<JobHazardListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardListDto>>>();

    [RequirePermission(Permissions.JobHazardRead)]
    public Task<Result<JobHazardDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardRead)]
    public Task<Result<List<JobHazardComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardComboDto>>>();

}
