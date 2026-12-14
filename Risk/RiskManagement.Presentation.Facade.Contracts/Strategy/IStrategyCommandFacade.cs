using Epc.Company.Query;
using RiskManagement.Application.Contracts.Strategy;
namespace RiskManagement.Presentation.Facade.Contracts.Strategy;
public interface IStrategyCommandFacade
{
    Task<Result<Guid>> Create(CreateStrategyDto command);
    Task<Result<bool>> Edit(EditStrategyDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
