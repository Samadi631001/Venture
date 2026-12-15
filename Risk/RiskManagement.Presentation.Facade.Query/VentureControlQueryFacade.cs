using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControl;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureControlQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControlQueryFacade
{
    [RequirePermission(Permissions.VentureControlRead)]
    public async Task<Result<List<VentureControlListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlListDto>>>();

    [RequirePermission(Permissions.VentureControlRead)]
    public async Task<Result<VentureControlDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureControlDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControlRead)]
    public async Task<Result<List<VentureControlComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlComboDto>>>();
}
