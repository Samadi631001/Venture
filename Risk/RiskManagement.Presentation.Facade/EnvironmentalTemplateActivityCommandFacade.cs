using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalTemplateActivityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalTemplateActivityCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalTemplateActivityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalTemplateActivityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalTemplateActivityDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalTemplateActivityDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalTemplateActivityDto, Result<bool>>(new DeleteEnvironmentalTemplateActivityDto { Guid = guid, Revision = revision });
}
