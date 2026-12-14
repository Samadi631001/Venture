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
    public Task<Result<List<ImpactListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ImpactListDto>>>();

    [RequirePermission(Permissions.ImpactRead)]
    public Task<Result<ImpactDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ImpactDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImpactRead)]
    public Task<Result<List<ImpactComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ImpactComboDto>>>();

}
