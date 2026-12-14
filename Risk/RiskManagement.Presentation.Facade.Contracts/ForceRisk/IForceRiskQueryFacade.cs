using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ForceRisk;
namespace RiskManagement.Presentation.Facade.Contracts.ForceRisk;
public interface IForceRiskQueryFacade
{
    Task<Result<List<ForceRiskListDto>>> List();
    Task<Result<ForceRiskDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ForceRiskComboDto>>> GetForCombo();
}
