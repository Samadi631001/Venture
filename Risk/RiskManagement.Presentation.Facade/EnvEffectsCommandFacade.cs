using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvEffects;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvEffectsCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvEffectsCommandFacade
{
    [RequirePermission(Permissions.EnvEffectsWrite)]
    public Task<Result<Guid>> Create(CreateEnvEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvEffectsDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvEffectsWrite)]
    public Task<Result<bool>> Edit(EditEnvEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvEffectsDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvEffectsDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvEffectsDto, Result<bool>>(new DeleteEnvEffectsDto(guid, revision));

}
