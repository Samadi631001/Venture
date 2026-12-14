using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Imediacy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Imediacy;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ImediacyQueryFacade(IQueryBusAsync queryBusAsync) : IImediacyQueryFacade
{
    [RequirePermission(Permissions.ImediacyRead)]
    public Task<Result<List<ImediacyListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ImediacyListDto>>>();

    [RequirePermission(Permissions.ImediacyRead)]
    public Task<Result<ImediacyDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ImediacyDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImediacyRead)]
    public Task<Result<List<ImediacyComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ImediacyComboDto>>>();

}
