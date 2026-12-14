using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;
namespace RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
public interface IRiskSeverityQueryFacade
{
    Task<Result<List<RiskSeverityListDto>>> List();
    Task<Result<RiskSeverityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskSeverityComboDto>>> GetForCombo();
}
