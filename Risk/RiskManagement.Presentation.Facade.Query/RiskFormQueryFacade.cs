using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskForm;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskForm;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskFormQueryFacade(IQueryBusAsync queryBusAsync) : IRiskFormQueryFacade
{
    [RequirePermission(Permissions.RiskFormRead)]
    public Task<Result<List<RiskFormListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskFormListDto>>>();

    [RequirePermission(Permissions.RiskFormRead)]
    public Task<Result<RiskFormDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskFormDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskFormRead)]
    public Task<Result<List<RiskFormComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskFormComboDto>>>();

}
