using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskTypeInside;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskTypeInside;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskTypeInsideCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskTypeInsideCommandFacade
{
    [RequirePermission(Permissions.RiskTypeInsideWrite)]
    public Task<Result<Guid>> Create(CreateRiskTypeInsideDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskTypeInsideDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskTypeInsideWrite)]
    public Task<Result<bool>> Edit(EditRiskTypeInsideDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskTypeInsideDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskTypeInsideDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskTypeInsideDto, Result<bool>>(new DeleteRiskTypeInsideDto(guid, revision));

}
