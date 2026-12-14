using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityComControl;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class IdentityComControlCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIdentityComControlCommandFacade
{
    [RequirePermission(Permissions.IdentityComControlWrite)]
    public Task<Result<Guid>> Create(CreateIdentityComControlDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateIdentityComControlDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentityComControlWrite)]
    public Task<Result<bool>> Edit(EditIdentityComControlDto command) =>
        responsiveCommandBusAsync.Dispatch<EditIdentityComControlDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentityComControlDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteIdentityComControlDto, Result<bool>>(new DeleteIdentityComControlDto(guid, revision));

}
