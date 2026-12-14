using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityHeader;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class IdentityHeaderCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IIdentityHeaderCommandFacade
{
    [RequirePermission(Permissions.IdentityHeaderWrite)]
    public Task<Result<Guid>> Create(CreateIdentityHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateIdentityHeaderDto, Result<Guid>>(command);

    [RequirePermission(Permissions.IdentityHeaderWrite)]
    public Task<Result<bool>> Edit(EditIdentityHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<EditIdentityHeaderDto, Result<bool>>(command);

    [RequirePermission(Permissions.IdentityHeaderDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteIdentityHeaderDto, Result<bool>>(new DeleteIdentityHeaderDto(guid, revision));

}
