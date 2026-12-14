using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureControlStatusCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControlStatusCommandFacade
{
    [RequirePermission(Permissions.VentureControlStatusWrite)]
    public Task<Result<Guid>> Create(CreateVentureControlStatusDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureControlStatusDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControlStatusWrite)]
    public Task<Result<bool>> Edit(EditVentureControlStatusDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureControlStatusDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControlStatusDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureControlStatusDto, Result<bool>>(new DeleteVentureControlStatusDto { Guid = guid, Revision = revision });

}
