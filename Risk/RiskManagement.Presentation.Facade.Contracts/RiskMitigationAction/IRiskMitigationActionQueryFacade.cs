using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;
namespace RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
public interface IRiskMitigationActionQueryFacade
{
    Task<Result<List<RiskMitigationActionListDto>>> List();
    Task<Result<RiskMitigationActionDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskMitigationActionComboDto>>> GetForCombo();
}
