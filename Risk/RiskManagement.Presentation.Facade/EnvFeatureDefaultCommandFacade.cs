using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureDefault;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureDefault;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvFeatureDefaultCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvFeatureDefaultCommandFacade
{
    [RequirePermission(Permissions.EnvFeatureDefaultWrite)]
    public Task<Result<Guid>> Create(CreateEnvFeatureDefaultDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvFeatureDefaultDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvFeatureDefaultWrite)]
    public Task<Result<bool>> Edit(EditEnvFeatureDefaultDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvFeatureDefaultDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvFeatureDefaultDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvFeatureDefaultDto, Result<bool>>(new DeleteEnvFeatureDefaultDto(guid, revision));

}
