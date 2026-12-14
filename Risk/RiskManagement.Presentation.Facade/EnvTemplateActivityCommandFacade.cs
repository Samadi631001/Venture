using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateActivity;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvTemplateActivityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvTemplateActivityCommandFacade
{
    [RequirePermission(Permissions.EnvTemplateActivityWrite)]
    public Task<Result<Guid>> Create(CreateEnvTemplateActivityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvTemplateActivityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvTemplateActivityWrite)]
    public Task<Result<bool>> Edit(EditEnvTemplateActivityDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvTemplateActivityDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvTemplateActivityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvTemplateActivityDto, Result<bool>>(new DeleteEnvTemplateActivityDto(guid, revision));

}
