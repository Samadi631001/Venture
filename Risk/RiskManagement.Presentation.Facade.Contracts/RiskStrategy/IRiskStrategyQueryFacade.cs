using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;
namespace RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
public interface IRiskStrategyQueryFacade
{
    Task<Result<List<RiskStrategyListDto>>> List();
    Task<Result<RiskStrategyDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskStrategyComboDto>>> GetForCombo();
}
