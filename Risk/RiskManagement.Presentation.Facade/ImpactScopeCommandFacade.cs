using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImpactScope;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImpactScope;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ImpactScopeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImpactScopeCommandFacade
{
    [RequirePermission(Permissions.ImpactScopeWrite)]
    public Task<Result<Guid>> Create(CreateImpactScopeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateImpactScopeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImpactScopeWrite)]
    public Task<Result<bool>> Edit(EditImpactScopeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditImpactScopeDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImpactScopeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteImpactScopeDto, Result<bool>>(new DeleteImpactScopeDto { Guid = guid, Revision = revision });

}
