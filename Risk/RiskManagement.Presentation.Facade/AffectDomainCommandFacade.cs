using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.AffectDomain;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.AffectDomain;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class AffectDomainCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IAffectDomainCommandFacade
{
    [RequirePermission(Permissions.AffectDomainWrite)]
    public Task<Result<Guid>> Create(CreateAffectDomainDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateAffectDomainDto, Result<Guid>>(command);

    [RequirePermission(Permissions.AffectDomainWrite)]
    public Task<Result<bool>> Edit(EditAffectDomainDto command) =>
        responsiveCommandBusAsync.Dispatch<EditAffectDomainDto, Result<bool>>(command);

    [RequirePermission(Permissions.AffectDomainDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteAffectDomainDto, Result<bool>>(new DeleteAffectDomainDto(guid, revision));

}
