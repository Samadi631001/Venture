using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ConsequenceQueryFacade(IQueryBusAsync queryBusAsync) : IConsequenceQueryFacade
{
    [RequirePermission(Permissions.ConsequenceRead)]
    public Task<Result<List<ConsequenceListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ConsequenceListDto>>>();

    [RequirePermission(Permissions.ConsequenceRead)]
    public Task<Result<ConsequenceDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ConsequenceDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ConsequenceRead)]
    public Task<Result<List<ConsequenceComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ConsequenceComboDto>>>();

}
