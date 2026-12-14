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
    public Task<Result<Guid>> Create(CreateEnvironmentalEffectLinkDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalEffectLinkDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalEffectLinkDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalEffectLinkDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalEffectLinkDto, Result<bool>>(new DeleteEnvironmentalEffectLinkDto { Guid = guid, Revision = revision });

}
