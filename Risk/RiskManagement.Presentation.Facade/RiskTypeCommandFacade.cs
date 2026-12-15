using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskTypeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskTypeCommandFacade
{
    [RequirePermission(Permissions.RiskTypeWrite)]
    public async Task<Result<Guid>> Create(CreateRiskTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskTypeWrite)]
    public async Task<Result<bool>> Edit(EditRiskTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskTypeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskTypeDto, Result<bool>>(new DeleteRiskTypeDto { Guid = guid, Revision = revision });
}
