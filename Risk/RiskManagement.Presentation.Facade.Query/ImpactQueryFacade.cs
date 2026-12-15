using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ImpactQueryFacade(IQueryBusAsync queryBusAsync) : IImpactQueryFacade
{
    [RequirePermission(Permissions.ImpactRead)]
    public async Task<Result<List<ImpactListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ImpactListDto>>>();

    [RequirePermission(Permissions.ImpactRead)]
    public async Task<Result<ImpactDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ImpactDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImpactRead)]
    public async Task<Result<List<ImpactComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ImpactComboDto>>>();
}
