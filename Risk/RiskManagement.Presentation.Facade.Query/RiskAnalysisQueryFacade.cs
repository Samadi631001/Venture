using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskAnalysisQueryFacade(IQueryBusAsync queryBusAsync) : IRiskAnalysisQueryFacade
{
    [RequirePermission(Permissions.RiskAnalysisRead)]
    public async Task<Result<List<RiskAnalysisListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskAnalysisListDto>>>();

    [RequirePermission(Permissions.RiskAnalysisRead)]
    public async Task<Result<RiskAnalysisDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskAnalysisRead)]
    public async Task<Result<List<RiskAnalysisComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskAnalysisComboDto>>>();
}
