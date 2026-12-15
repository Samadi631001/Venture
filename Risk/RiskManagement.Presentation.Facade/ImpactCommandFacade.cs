using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ImpactCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImpactCommandFacade
{
    [RequirePermission(Permissions.ImpactWrite)]
    public async Task<Result<Guid>> Create(CreateImpactDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateImpactDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImpactWrite)]
    public async Task<Result<bool>> Edit(EditImpactDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditImpactDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImpactDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteImpactDto, Result<bool>>(new DeleteImpactDto { Guid = guid, Revision = revision });
}
