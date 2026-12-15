using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureQueryFacade(IQueryBusAsync queryBusAsync) : IVentureQueryFacade
{
    [RequirePermission(Permissions.VentureRead)]
    public async Task<Result<List<VentureListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureListDto>>>();

    [RequirePermission(Permissions.VentureRead)]
    public async Task<Result<VentureDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureRead)]
    public async Task<Result<List<VentureComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureComboDto>>>();
}
