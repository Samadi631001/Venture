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
    public async Task<Result<List<ControlHeaderListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ControlHeaderListDto>>>();

    [RequirePermission(Permissions.ControlHeaderRead)]
    public async Task<Result<ControlHeaderDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ControlHeaderDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ControlHeaderRead)]
    public async Task<Result<List<ControlHeaderComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ControlHeaderComboDto>>>();
}
