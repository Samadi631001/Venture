using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormAccess;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskFormAccess;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskFormAccessCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskFormAccessCommandFacade
{
    [RequirePermission(Permissions.RiskFormAccessWrite)]
    public Task<Result<Guid>> Create(CreateRiskFormAccessDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskFormAccessDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskFormAccessWrite)]
    public Task<Result<bool>> Edit(EditRiskFormAccessDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskFormAccessDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskFormAccessDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskFormAccessDto, Result<bool>>(new DeleteRiskFormAccessDto(guid, revision));

}
