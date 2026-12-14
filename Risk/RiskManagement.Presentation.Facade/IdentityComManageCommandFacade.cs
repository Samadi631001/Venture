using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComManage;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityComManage;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class IdentityComManageCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIdentityComManageCommandFacade
{
    [RequirePermission(Permissions.IdentityComManageWrite)]
    public Task<Result<Guid>> Create(CreateIdentityComManageDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateIdentityComManageDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentityComManageWrite)]
    public Task<Result<bool>> Edit(EditIdentityComManageDto command) =>
        responsiveCommandBusAsync.Dispatch<EditIdentityComManageDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentityComManageDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteIdentityComManageDto, Result<bool>>(new DeleteIdentityComManageDto(guid, revision));

}
