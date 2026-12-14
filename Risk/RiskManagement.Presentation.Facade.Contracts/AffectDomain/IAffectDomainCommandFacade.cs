using Epc.Company.Query;
using RiskManagement.Application.Contracts.AffectDomain;
namespace RiskManagement.Presentation.Facade.Contracts.AffectDomain;
public interface IAffectDomainCommandFacade
{
    Task<Result<Guid>> Create(CreateAffectDomainDto command);
    Task<Result<bool>> Edit(EditAffectDomainDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
