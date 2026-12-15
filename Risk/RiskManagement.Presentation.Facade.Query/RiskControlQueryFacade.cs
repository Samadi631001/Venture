using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskControl;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskControlQueryFacade(IQueryBusAsync queryBusAsync) : IRiskControlQueryFacade
{
    [RequirePermission(Permissions.RiskControlRead)]
    public async Task<Result<List<RiskControlListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskControlListDto>>>();

    [RequirePermission(Permissions.RiskControlRead)]
    public async Task<Result<RiskControlDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskControlDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskControlRead)]
    public async Task<Result<List<RiskControlComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskControlComboDto>>>();
}
