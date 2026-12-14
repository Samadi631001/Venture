using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositive;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePositive;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VenturePositiveCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVenturePositiveCommandFacade
{
    [RequirePermission(Permissions.VenturePositiveWrite)]
    public Task<Result<Guid>> Create(CreateVenturePositiveDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVenturePositiveDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VenturePositiveWrite)]
    public Task<Result<bool>> Edit(EditVenturePositiveDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVenturePositiveDto, Result<bool>>(command);

    [RequirePermission(Permissions.VenturePositiveDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVenturePositiveDto, Result<bool>>(new DeleteVenturePositiveDto(guid, revision));

}
