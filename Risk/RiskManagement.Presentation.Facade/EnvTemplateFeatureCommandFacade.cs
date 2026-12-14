using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateFeature;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateFeature;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvTemplateFeatureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvTemplateFeatureCommandFacade
{
    [RequirePermission(Permissions.EnvTemplateFeatureWrite)]
    public Task<Result<Guid>> Create(CreateEnvTemplateFeatureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvTemplateFeatureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvTemplateFeatureWrite)]
    public Task<Result<bool>> Edit(EditEnvTemplateFeatureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvTemplateFeatureDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvTemplateFeatureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvTemplateFeatureDto, Result<bool>>(new DeleteEnvTemplateFeatureDto(guid, revision));

}
