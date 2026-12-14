using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VenturePeriodCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVenturePeriodCommandFacade
{
    [RequirePermission(Permissions.VenturePeriodWrite)]
    public Task<Result<Guid>> Create(CreateVenturePeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVenturePeriodDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VenturePeriodWrite)]
    public Task<Result<bool>> Edit(EditVenturePeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVenturePeriodDto, Result<bool>>(command);

    [RequirePermission(Permissions.VenturePeriodDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVenturePeriodDto, Result<bool>>(new DeleteVenturePeriodDto { Guid = guid, Revision = revision });

}
