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
    public Task<Result<Guid>> Create(CreateEnvironmentalTemplateUnitDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalTemplateUnitDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalTemplateUnitDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalTemplateUnitDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalTemplateUnitDto, Result<bool>>(new DeleteEnvironmentalTemplateUnitDto { Guid = guid, Revision = revision });

}
