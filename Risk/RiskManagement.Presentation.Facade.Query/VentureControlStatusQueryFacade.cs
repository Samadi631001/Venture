using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureControlStatusQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControlStatusQueryFacade
{
    [RequirePermission(Permissions.VentureControlStatusRead)]
    public async Task<Result<List<VentureControlStatusListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlStatusListDto>>>();

    [RequirePermission(Permissions.VentureControlStatusRead)]
    public async Task<Result<VentureControlStatusDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureControlStatusDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControlStatusRead)]
    public async Task<Result<List<VentureControlStatusComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlStatusComboDto>>>();
}
