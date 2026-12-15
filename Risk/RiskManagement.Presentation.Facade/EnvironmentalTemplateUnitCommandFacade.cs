using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalTemplateUnitCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalTemplateUnitCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalTemplateUnitDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalTemplateUnitDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalTemplateUnitDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalTemplateUnitDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalTemplateUnitDto, Result<bool>>(new DeleteEnvironmentalTemplateUnitDto { Guid = guid, Revision = revision });
}
