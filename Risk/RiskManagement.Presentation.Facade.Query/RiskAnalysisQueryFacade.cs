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
    public Task<Result<List<RiskAnalysisListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskAnalysisListDto>>>();

    [RequirePermission(Permissions.RiskAnalysisRead)]
    public Task<Result<RiskAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskAnalysisDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskAnalysisRead)]
    public Task<Result<List<RiskAnalysisComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskAnalysisComboDto>>>();

}
