using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoEffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DominoEffect;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class DominoEffectCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IDominoEffectCommandFacade
{
    [RequirePermission(Permissions.DominoEffectWrite)]
    public Task<Result<Guid>> Create(CreateDominoEffectDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateDominoEffectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.DominoEffectWrite)]
    public Task<Result<bool>> Edit(EditDominoEffectDto command) =>
        responsiveCommandBusAsync.Dispatch<EditDominoEffectDto, Result<bool>>(command);

    [RequirePermission(Permissions.DominoEffectDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteDominoEffectDto, Result<bool>>(new DeleteDominoEffectDto { Guid = guid, Revision = revision });

}
