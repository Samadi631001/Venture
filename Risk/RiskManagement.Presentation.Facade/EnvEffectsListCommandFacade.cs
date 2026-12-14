using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffectsList;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvEffectsList;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvEffectsListCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvEffectsListCommandFacade
{
    [RequirePermission(Permissions.EnvEffectsListWrite)]
    public Task<Result<Guid>> Create(CreateEnvEffectsListDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvEffectsListDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvEffectsListWrite)]
    public Task<Result<bool>> Edit(EditEnvEffectsListDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvEffectsListDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvEffectsListDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvEffectsListDto, Result<bool>>(new DeleteEnvEffectsListDto(guid, revision));

}
