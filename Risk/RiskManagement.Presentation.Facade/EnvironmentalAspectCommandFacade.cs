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
    public Task<Result<Guid>> Create(CreateEnvironmentalAspectDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAspectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalAspectDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalAspectDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAspectDto, Result<bool>>(new DeleteEnvironmentalAspectDto { Guid = guid, Revision = revision });

}
