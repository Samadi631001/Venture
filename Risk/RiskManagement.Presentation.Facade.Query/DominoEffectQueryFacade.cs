using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoEffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DominoEffect;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class DominoEffectQueryFacade(IQueryBusAsync queryBusAsync) : IDominoEffectQueryFacade
{
    [RequirePermission(Permissions.DominoEffectRead)]
    public Task<Result<List<DominoEffectListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<DominoEffectListDto>>>();

    [RequirePermission(Permissions.DominoEffectRead)]
    public Task<Result<DominoEffectDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<DominoEffectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DominoEffectRead)]
    public Task<Result<List<DominoEffectComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<DominoEffectComboDto>>>();

}
