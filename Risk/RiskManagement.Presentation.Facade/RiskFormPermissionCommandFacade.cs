using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormPermission;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskFormPermissionCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskFormPermissionCommandFacade
{
    [RequirePermission(Permissions.RiskFormPermissionWrite)]
    public async Task<Result<Guid>> Create(CreateRiskFormPermissionDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskFormPermissionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskFormPermissionWrite)]
    public async Task<Result<bool>> Edit(EditRiskFormPermissionDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskFormPermissionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskFormPermissionDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskFormPermissionDto, Result<bool>>(new DeleteRiskFormPermissionDto { Guid = guid, Revision = revision });
}
