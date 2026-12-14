using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponse;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponse;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureResponseCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureResponseCommandFacade
{
    [RequirePermission(Permissions.VentureResponseWrite)]
    public Task<Result<Guid>> Create(CreateVentureResponseDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureResponseDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureResponseWrite)]
    public Task<Result<bool>> Edit(EditVentureResponseDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureResponseDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureResponseDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureResponseDto, Result<bool>>(new DeleteVentureResponseDto { Guid = guid, Revision = revision });

}
