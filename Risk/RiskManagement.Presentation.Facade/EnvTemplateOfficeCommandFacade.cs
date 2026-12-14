using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateOffice;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateOffice;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvTemplateOfficeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvTemplateOfficeCommandFacade
{
    [RequirePermission(Permissions.EnvTemplateOfficeWrite)]
    public Task<Result<Guid>> Create(CreateEnvTemplateOfficeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvTemplateOfficeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvTemplateOfficeWrite)]
    public Task<Result<bool>> Edit(EditEnvTemplateOfficeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvTemplateOfficeDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvTemplateOfficeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvTemplateOfficeDto, Result<bool>>(new DeleteEnvTemplateOfficeDto(guid, revision));

}
