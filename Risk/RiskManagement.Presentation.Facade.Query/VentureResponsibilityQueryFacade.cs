using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibility;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureResponsibilityQueryFacade(IQueryBusAsync queryBusAsync) : IVentureResponsibilityQueryFacade
{
    [RequirePermission(Permissions.VentureResponsibilityRead)]
    public async Task<Result<List<VentureResponsibilityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureResponsibilityListDto>>>();

    [RequirePermission(Permissions.VentureResponsibilityRead)]
    public async Task<Result<VentureResponsibilityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureResponsibilityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureResponsibilityRead)]
    public async Task<Result<List<VentureResponsibilityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureResponsibilityComboDto>>>();
}
