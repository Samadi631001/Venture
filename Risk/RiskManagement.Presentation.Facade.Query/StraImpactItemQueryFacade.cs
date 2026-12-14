using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.StraImpactItem;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class StraImpactItemQueryFacade(IQueryBusAsync queryBusAsync) : IStraImpactItemQueryFacade
{
    [RequirePermission(Permissions.StraImpactItemRead)]
    public Task<Result<List<StraImpactItemListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<StraImpactItemListDto>>>();

    [RequirePermission(Permissions.StraImpactItemRead)]
    public Task<Result<StraImpactItemDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<StraImpactItemDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.StraImpactItemRead)]
    public Task<Result<List<StraImpactItemComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<StraImpactItemComboDto>>>();

}
