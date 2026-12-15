using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureMerge;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureMerge;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureMergeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureMergeCommandFacade
{
    [RequirePermission(Permissions.VentureMergeWrite)]
    public async Task<Result<Guid>> Create(CreateVentureMergeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureMergeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureMergeWrite)]
    public async Task<Result<bool>> Edit(EditVentureMergeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureMergeDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureMergeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureMergeDto, Result<bool>>(new DeleteVentureMergeDto { Guid = guid, Revision = revision });
}
