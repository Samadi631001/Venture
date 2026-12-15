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
    public async Task<Result<Guid>> Create(CreateEnvironmentalTemplateAspectDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalTemplateAspectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalTemplateAspectDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalTemplateAspectDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalTemplateAspectDto, Result<bool>>(new DeleteEnvironmentalTemplateAspectDto { Guid = guid, Revision = revision });
}
