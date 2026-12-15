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
    public async Task<Result<Guid>> Create(CreateRiskMitigationActionDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskMitigationActionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskMitigationActionWrite)]
    public async Task<Result<bool>> Edit(EditRiskMitigationActionDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskMitigationActionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskMitigationActionDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskMitigationActionDto, Result<bool>>(new DeleteRiskMitigationActionDto { Guid = guid, Revision = revision });
}
