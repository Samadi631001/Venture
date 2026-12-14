using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumnName;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureColumnName;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureColumnNameCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureColumnNameCommandFacade
{
    [RequirePermission(Permissions.VentureColumnNameWrite)]
    public Task<Result<Guid>> Create(CreateVentureColumnNameDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureColumnNameDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureColumnNameWrite)]
    public Task<Result<bool>> Edit(EditVentureColumnNameDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureColumnNameDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureColumnNameDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureColumnNameDto, Result<bool>>(new DeleteVentureColumnNameDto(guid, revision));

}
