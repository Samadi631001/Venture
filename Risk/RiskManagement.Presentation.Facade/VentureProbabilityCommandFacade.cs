using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureProbability;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureProbabilityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureProbabilityCommandFacade
{
    [RequirePermission(Permissions.VentureProbabilityWrite)]
    public async Task<Result<Guid>> Create(CreateVentureProbabilityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureProbabilityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureProbabilityWrite)]
    public async Task<Result<bool>> Edit(EditVentureProbabilityDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureProbabilityDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureProbabilityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureProbabilityDto, Result<bool>>(new DeleteVentureProbabilityDto { Guid = guid, Revision = revision });
}
