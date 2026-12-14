using Epc.Company.Query;
using RiskManagement.Application.Contracts.Impact;
namespace RiskManagement.Presentation.Facade.Contracts.Impact;
public interface IImpactCommandFacade
{
    Task<Result<Guid>> Create(CreateImpactDto command);
    Task<Result<bool>> Edit(EditImpactDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
