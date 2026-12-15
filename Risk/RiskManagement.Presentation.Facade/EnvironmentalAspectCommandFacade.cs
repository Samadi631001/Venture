using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class EnvironmentalAspectCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalAspectCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalAspectWrite)]
    public async Task<Result<Guid>> Create(CreateEnvironmentalAspectDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAspectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalAspectDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalAspectDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAspectDto, Result<bool>>(new DeleteEnvironmentalAspectDto { Guid = guid, Revision = revision });
}
