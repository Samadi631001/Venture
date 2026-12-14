using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
public interface IRiskAnalysisQueryFacade
{
    Task<Result<List<RiskAnalysisListDto>>> List();
    Task<Result<RiskAnalysisDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskAnalysisComboDto>>> GetForCombo();
}
