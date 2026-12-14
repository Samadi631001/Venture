using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImpactScope;
namespace RiskManagement.Presentation.Facade.Contracts.ImpactScope;
public interface IImpactScopeCommandFacade
{
    Task<Result<Guid>> Create(CreateImpactScopeDto command);
    Task<Result<bool>> Edit(EditImpactScopeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
