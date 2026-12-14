using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.StraImpactItem;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.StraImpactItem;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class StraImpactItemCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IStraImpactItemCommandFacade
{
    [RequirePermission(Permissions.StraImpactItemWrite)]
    public Task<Result<Guid>> Create(CreateStraImpactItemDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateStraImpactItemDto, Result<Guid>>(command);

    [RequirePermission(Permissions.StraImpactItemWrite)]
    public Task<Result<bool>> Edit(EditStraImpactItemDto command) =>
        responsiveCommandBusAsync.Dispatch<EditStraImpactItemDto, Result<bool>>(command);

    [RequirePermission(Permissions.StraImpactItemDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteStraImpactItemDto, Result<bool>>(new DeleteStraImpactItemDto(guid, revision));

}
