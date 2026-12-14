using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureCommandFacade
{
    [RequirePermission(Permissions.VentureWrite)]
    public Task<Result<Guid>> Create(CreateVentureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureWrite)]
    public Task<Result<bool>> Edit(EditVentureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureDto, Result<bool>>(new DeleteVentureDto { Guid = guid, Revision = revision });

}
