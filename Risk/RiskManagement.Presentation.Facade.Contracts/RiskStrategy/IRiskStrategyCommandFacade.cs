using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskStrategy;
namespace RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
public interface IRiskStrategyCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskStrategyDto command);
    Task<Result<bool>> Edit(EditRiskStrategyDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
