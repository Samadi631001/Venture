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
    public async Task<Result<Guid>> Create(CreateImpactScopeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateImpactScopeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImpactScopeWrite)]
    public async Task<Result<bool>> Edit(EditImpactScopeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditImpactScopeDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImpactScopeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteImpactScopeDto, Result<bool>>(new DeleteImpactScopeDto { Guid = guid, Revision = revision });
}
