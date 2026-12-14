using Epc.Company.Query;
using RiskManagement.Application.Contracts.StrategyImpactItem;
namespace RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
public interface IStrategyImpactItemCommandFacade
{
    Task<Result<Guid>> Create(CreateStrategyImpactItemDto command);
    Task<Result<bool>> Edit(EditStrategyImpactItemDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
