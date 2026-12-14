using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;
namespace RiskManagement.Presentation.Facade.Contracts.RiskAnalysisLog;
public interface IRiskAnalysisLogQueryFacade
{
    Task<Result<List<RiskAnalysisLogListDto>>> List();
    Task<Result<RiskAnalysisLogDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskAnalysisLogComboDto>>> GetForCombo();
}
