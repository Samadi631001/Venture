using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;
namespace RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
public interface IStrategyImpactItemQueryFacade
{
    Task<Result<List<StrategyImpactItemListDto>>> List();
    Task<Result<StrategyImpactItemDetailDto>> GetDetails(Guid guid);
    Task<Result<List<StrategyImpactItemComboDto>>> GetForCombo();
}
