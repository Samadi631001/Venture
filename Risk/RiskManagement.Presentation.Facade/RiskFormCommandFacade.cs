using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskForm;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskForm;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskFormCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskFormCommandFacade
{
    [RequirePermission(Permissions.RiskFormWrite)]
    public Task<Result<Guid>> Create(CreateRiskFormDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskFormDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskFormWrite)]
    public Task<Result<bool>> Edit(EditRiskFormDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskFormDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskFormDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskFormDto, Result<bool>>(new DeleteRiskFormDto(guid, revision));

}
