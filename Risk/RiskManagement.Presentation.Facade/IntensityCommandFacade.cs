using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Intensity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Intensity;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class IntensityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIntensityCommandFacade
{
    [RequirePermission(Permissions.IntensityWrite)]
    public Task<Result<Guid>> Create(CreateIntensityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateIntensityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IntensityWrite)]
    public Task<Result<bool>> Edit(EditIntensityDto command) =>
        responsiveCommandBusAsync.Dispatch<EditIntensityDto, Result<bool>>(command);

    [RequirePermission(Permissions.IntensityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteIntensityDto, Result<bool>>(new DeleteIntensityDto { Guid = guid, Revision = revision });

}
