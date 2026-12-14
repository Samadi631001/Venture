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
    public Task<Result<Guid>> Create(CreateRiskFormPermissionDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskFormPermissionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskFormPermissionWrite)]
    public Task<Result<bool>> Edit(EditRiskFormPermissionDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskFormPermissionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskFormPermissionDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskFormPermissionDto, Result<bool>>(new DeleteRiskFormPermissionDto { Guid = guid, Revision = revision });

}
