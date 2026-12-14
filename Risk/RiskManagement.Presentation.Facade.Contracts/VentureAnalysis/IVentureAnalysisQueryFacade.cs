using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
public interface IVentureAnalysisQueryFacade
{
    Task<Result<List<VentureAnalysisListDto>>> List();
    Task<Result<VentureAnalysisDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureAnalysisComboDto>>> GetForCombo();
}
