using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskControl;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskControlCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskControlCommandFacade
{
    [RequirePermission(Permissions.RiskControlWrite)]
    public async Task<Result<Guid>> Create(CreateRiskControlDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskControlDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskControlWrite)]
    public async Task<Result<bool>> Edit(EditRiskControlDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskControlDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskControlDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskControlDto, Result<bool>>(new DeleteRiskControlDto { Guid = guid, Revision = revision });
}
