using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvironmentalAspectDefaultCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalAspectDefaultCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
    public Task<Result<Guid>> Create(CreateEnvironmentalAspectDefaultDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAspectDefaultDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalAspectDefaultDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalAspectDefaultDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAspectDefaultDto, Result<bool>>(new DeleteEnvironmentalAspectDefaultDto { Guid = guid, Revision = revision });

}
