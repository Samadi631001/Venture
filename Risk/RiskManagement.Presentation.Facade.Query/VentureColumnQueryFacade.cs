using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureColumnQueryFacade(IQueryBusAsync queryBusAsync) : IVentureColumnQueryFacade
{
    [RequirePermission(Permissions.VentureColumnRead)]
    public async Task<Result<List<VentureColumnListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureColumnListDto>>>();

    [RequirePermission(Permissions.VentureColumnRead)]
    public async Task<Result<VentureColumnDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureColumnDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureColumnRead)]
    public async Task<Result<List<VentureColumnComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureColumnComboDto>>>();
}
