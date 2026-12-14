using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Durance;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Durance;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class DuranceQueryFacade(IQueryBusAsync queryBusAsync) : IDuranceQueryFacade
{
    [RequirePermission(Permissions.DuranceRead)]
    public Task<Result<List<DuranceListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<DuranceListDto>>>();

    [RequirePermission(Permissions.DuranceRead)]
    public Task<Result<DuranceDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<DuranceDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DuranceRead)]
    public Task<Result<List<DuranceComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<DuranceComboDto>>>();

}
