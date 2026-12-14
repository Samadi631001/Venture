using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoAffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DominoAffect;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class DominoAffectCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IDominoAffectCommandFacade
{
    [RequirePermission(Permissions.DominoAffectWrite)]
    public Task<Result<Guid>> Create(CreateDominoAffectDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateDominoAffectDto, Result<Guid>>(command);

    [RequirePermission(Permissions.DominoAffectWrite)]
    public Task<Result<bool>> Edit(EditDominoAffectDto command) =>
        responsiveCommandBusAsync.Dispatch<EditDominoAffectDto, Result<bool>>(command);

    [RequirePermission(Permissions.DominoAffectDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteDominoAffectDto, Result<bool>>(new DeleteDominoAffectDto(guid, revision));

}
