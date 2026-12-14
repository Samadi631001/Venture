using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeature;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeature;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvFeatureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvFeatureCommandFacade
{
    [RequirePermission(Permissions.EnvFeatureWrite)]
    public Task<Result<Guid>> Create(CreateEnvFeatureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvFeatureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvFeatureWrite)]
    public Task<Result<bool>> Edit(EditEnvFeatureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvFeatureDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvFeatureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvFeatureDto, Result<bool>>(new DeleteEnvFeatureDto(guid, revision));

}
