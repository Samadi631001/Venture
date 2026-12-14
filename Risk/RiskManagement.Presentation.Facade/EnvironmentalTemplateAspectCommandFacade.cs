using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvironmentalTemplateAspectCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalTemplateAspectCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
    public Task<Result<Guid>> Create(CreateEnvironmentalTemplateAspectDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalTemplateAspectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalTemplateAspectDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalTemplateAspectDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalTemplateAspectDto, Result<bool>>(new DeleteEnvironmentalTemplateAspectDto { Guid = guid, Revision = revision });

}
