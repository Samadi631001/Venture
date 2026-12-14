using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DominoAffect;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class DominoAffectQueryFacade(IQueryBusAsync queryBusAsync) : IDominoAffectQueryFacade
{
    [RequirePermission(Permissions.DominoAffectRead)]
    public Task<Result<List<DominoAffectListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<DominoAffectListDto>>>();

    [RequirePermission(Permissions.DominoAffectRead)]
    public Task<Result<DominoAffectDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<DominoAffectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DominoAffectRead)]
    public Task<Result<List<DominoAffectComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<DominoAffectComboDto>>>();

}
