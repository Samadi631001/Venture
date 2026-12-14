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
    public Task<Result<List<VentureAgentListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureAgentListDto>>>();

    [RequirePermission(Permissions.VentureAgentRead)]
    public Task<Result<VentureAgentDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureAgentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureAgentRead)]
    public Task<Result<List<VentureAgentComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureAgentComboDto>>>();

}
