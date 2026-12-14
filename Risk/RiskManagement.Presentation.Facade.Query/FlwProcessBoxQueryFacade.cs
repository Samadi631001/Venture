using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.FlwProcessBox;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.FlwProcessBox;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class FlwProcessBoxQueryFacade(IQueryBusAsync queryBusAsync) : IFlwProcessBoxQueryFacade
{
    [RequirePermission(Permissions.FlwProcessBoxRead)]
    public Task<Result<List<FlwProcessBoxListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<FlwProcessBoxListDto>>>();

    [RequirePermission(Permissions.FlwProcessBoxRead)]
    public Task<Result<FlwProcessBoxDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<FlwProcessBoxDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.FlwProcessBoxRead)]
    public Task<Result<List<FlwProcessBoxComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<FlwProcessBoxComboDto>>>();

}
