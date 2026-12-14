using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
namespace RiskManagement.Presentation.Facade.Contracts.RiskControl;
public interface IRiskControlQueryFacade
{
    Task<Result<List<RiskControlListDto>>> List();
    Task<Result<RiskControlDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskControlComboDto>>> GetForCombo();
}
