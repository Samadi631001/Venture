using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvActivity;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvActivityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvActivityCommandFacade
{
    [RequirePermission(Permissions.EnvActivityWrite)]
    public Task<Result<Guid>> Create(CreateEnvActivityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvActivityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvActivityWrite)]
    public Task<Result<bool>> Edit(EditEnvActivityDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvActivityDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvActivityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvActivityDto, Result<bool>>(new DeleteEnvActivityDto(guid, revision));

}
