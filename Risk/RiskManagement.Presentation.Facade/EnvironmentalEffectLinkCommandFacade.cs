using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffectLink;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalEffectLinkCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalEffectLinkCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalEffectLinkDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalEffectLinkDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalEffectLinkDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalEffectLinkDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalEffectLinkDto, Result<bool>>(new DeleteEnvironmentalEffectLinkDto { Guid = guid, Revision = revision });
}
