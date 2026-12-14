using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureStrategyImpact;
namespace RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
public interface IVentureStrategyImpactCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureStrategyImpactDto command);
    Task<Result<bool>> Edit(EditVentureStrategyImpactDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
