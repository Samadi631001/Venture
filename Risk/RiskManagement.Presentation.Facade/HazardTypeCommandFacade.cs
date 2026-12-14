using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.HazardType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.HazardType;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class HazardTypeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IHazardTypeCommandFacade
{
    [RequirePermission(Permissions.HazardTypeWrite)]
    public Task<Result<Guid>> Create(CreateHazardTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateHazardTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.HazardTypeWrite)]
    public Task<Result<bool>> Edit(EditHazardTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditHazardTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.HazardTypeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteHazardTypeDto, Result<bool>>(new DeleteHazardTypeDto { Guid = guid, Revision = revision });

}
