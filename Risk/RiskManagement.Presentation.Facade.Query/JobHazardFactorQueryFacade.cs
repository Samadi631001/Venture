using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class JobHazardFactorQueryFacade(IQueryBusAsync queryBusAsync) : IJobHazardFactorQueryFacade
{
    [RequirePermission(Permissions.JobHazardFactorRead)]
    public Task<Result<List<JobHazardFactorListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<JobHazardFactorListDto>>>();

    [RequirePermission(Permissions.JobHazardFactorRead)]
    public Task<Result<JobHazardFactorDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<JobHazardFactorDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardFactorRead)]
    public Task<Result<List<JobHazardFactorComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<JobHazardFactorComboDto>>>();

}
