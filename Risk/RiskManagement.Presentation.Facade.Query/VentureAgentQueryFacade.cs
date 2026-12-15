using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureAgent;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureAgentQueryFacade(IQueryBusAsync queryBusAsync) : IVentureAgentQueryFacade
{
    [RequirePermission(Permissions.VentureAgentRead)]
    public async Task<Result<List<VentureAgentListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureAgentListDto>>>();

    [RequirePermission(Permissions.VentureAgentRead)]
    public async Task<Result<VentureAgentDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureAgentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureAgentRead)]
    public async Task<Result<List<VentureAgentComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureAgentComboDto>>>();
}
