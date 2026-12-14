using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMain;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskMain;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskMainCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskMainCommandFacade
{
    [RequirePermission(Permissions.RiskMainWrite)]
    public Task<Result<Guid>> Create(CreateRiskMainDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskMainDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskMainWrite)]
    public Task<Result<bool>> Edit(EditRiskMainDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskMainDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskMainDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskMainDto, Result<bool>>(new DeleteRiskMainDto(guid, revision));

}
