using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysisLog;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskAnalysisLogQueryFacade(IQueryBusAsync queryBusAsync) : IRiskAnalysisLogQueryFacade
{
    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    public Task<Result<List<RiskAnalysisLogListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskAnalysisLogListDto>>>();

    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    public Task<Result<RiskAnalysisLogDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskAnalysisLogDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    public Task<Result<List<RiskAnalysisLogComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskAnalysisLogComboDto>>>();

}
