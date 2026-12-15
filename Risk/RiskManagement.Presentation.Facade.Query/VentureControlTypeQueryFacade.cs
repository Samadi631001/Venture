using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureControlTypeQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControlTypeQueryFacade
{
    [RequirePermission(Permissions.VentureControlTypeRead)]
    public async Task<Result<List<VentureControlTypeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlTypeListDto>>>();

    [RequirePermission(Permissions.VentureControlTypeRead)]
    public async Task<Result<VentureControlTypeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureControlTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControlTypeRead)]
    public async Task<Result<List<VentureControlTypeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureControlTypeComboDto>>>();
}
