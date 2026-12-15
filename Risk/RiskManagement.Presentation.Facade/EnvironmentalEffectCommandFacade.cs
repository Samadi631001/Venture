using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalEffectCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalEffectCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalEffectWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalEffectDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalEffectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalEffectDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalEffectDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalEffectDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalEffectDto, Result<bool>>(new DeleteEnvironmentalEffectDto { Guid = guid, Revision = revision });
}
