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
    public async Task<Result<List<VentureAnalysisListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureAnalysisListDto>>>();

    [RequirePermission(Permissions.VentureAnalysisRead)]
    public async Task<Result<VentureAnalysisDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureAnalysisRead)]
    public async Task<Result<List<VentureAnalysisComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureAnalysisComboDto>>>();
}
