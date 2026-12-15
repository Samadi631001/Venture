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
    public async Task<Result<Guid>> Create(CreateHazardTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateHazardTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.HazardTypeWrite)]
    public async Task<Result<bool>> Edit(EditHazardTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditHazardTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.HazardTypeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteHazardTypeDto, Result<bool>>(new DeleteHazardTypeDto { Guid = guid, Revision = revision });
}
