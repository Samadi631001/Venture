using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMitigationAction;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskMitigationActionCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskMitigationActionCommandFacade
{
    [RequirePermission(Permissions.RiskMitigationActionWrite)]
    public Task<Result<Guid>> Create(CreateRiskMitigationActionDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskMitigationActionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskMitigationActionWrite)]
    public Task<Result<bool>> Edit(EditRiskMitigationActionDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskMitigationActionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskMitigationActionDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskMitigationActionDto, Result<bool>>(new DeleteRiskMitigationActionDto { Guid = guid, Revision = revision });

}
