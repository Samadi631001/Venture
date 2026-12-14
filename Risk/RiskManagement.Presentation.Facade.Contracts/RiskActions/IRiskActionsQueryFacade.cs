using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskActions;
namespace RiskManagement.Presentation.Facade.Contracts.RiskActions;
public interface IRiskActionsQueryFacade
{
    Task<Result<List<RiskActionsListDto>>> List();
    Task<Result<RiskActionsDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskActionsComboDto>>> GetForCombo();
}
