using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskActions;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskActions;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskActionsCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskActionsCommandFacade
{
    [RequirePermission(Permissions.RiskActionsWrite)]
    public Task<Result<Guid>> Create(CreateRiskActionsDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskActionsDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskActionsWrite)]
    public Task<Result<bool>> Edit(EditRiskActionsDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskActionsDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskActionsDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskActionsDto, Result<bool>>(new DeleteRiskActionsDto(guid, revision));

}
