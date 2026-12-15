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
    public async Task<Result<List<JobHazardFactorListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<JobHazardFactorListDto>>>();

    [RequirePermission(Permissions.JobHazardFactorRead)]
    public async Task<Result<JobHazardFactorDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<JobHazardFactorDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.JobHazardFactorRead)]
    public async Task<Result<List<JobHazardFactorComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<JobHazardFactorComboDto>>>();
}
