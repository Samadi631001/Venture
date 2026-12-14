using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Strategy;
namespace RiskManagement.Presentation.Facade.Contracts.Strategy;
public interface IStrategyQueryFacade
{
    Task<Result<List<StrategyListDto>>> List();
    Task<Result<StrategyDetailDto>> GetDetails(Guid guid);
    Task<Result<List<StrategyComboDto>>> GetForCombo();
}
