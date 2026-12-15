using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Approach;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ApproachQueryFacade(IQueryBusAsync queryBusAsync) : IApproachQueryFacade
{
    [RequirePermission(Permissions.ApproachRead)]
    public async Task<Result<List<ApproachListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ApproachListDto>>>();

    [RequirePermission(Permissions.ApproachRead)]
    public async Task<Result<ApproachDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ApproachDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ApproachRead)]
    public async Task<Result<List<ApproachComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ApproachComboDto>>>();
}
