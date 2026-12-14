using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ControlHeader;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ControlHeaderQueryFacade(IQueryBusAsync queryBusAsync) : IControlHeaderQueryFacade
{
    [RequirePermission(Permissions.ControlHeaderRead)]
    public Task<Result<List<ControlHeaderListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ControlHeaderListDto>>>();

    [RequirePermission(Permissions.ControlHeaderRead)]
    public Task<Result<ControlHeaderDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ControlHeaderDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ControlHeaderRead)]
    public Task<Result<List<ControlHeaderComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ControlHeaderComboDto>>>();

}
