using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureAnalysisQueryFacade(IQueryBusAsync queryBusAsync) : IVentureAnalysisQueryFacade
{
    [RequirePermission(Permissions.VentureAnalysisRead)]
    public Task<Result<List<VentureAnalysisListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureAnalysisListDto>>>();

    [RequirePermission(Permissions.VentureAnalysisRead)]
    public Task<Result<VentureAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureAnalysisRead)]
    public Task<Result<List<VentureAnalysisComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureAnalysisComboDto>>>();

}
