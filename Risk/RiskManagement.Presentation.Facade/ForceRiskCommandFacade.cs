using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ForceRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ForceRisk;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ForceRiskCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IForceRiskCommandFacade
{
    [RequirePermission(Permissions.ForceRiskWrite)]
    public Task<Result<Guid>> Create(CreateForceRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateForceRiskDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ForceRiskWrite)]
    public Task<Result<bool>> Edit(EditForceRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<EditForceRiskDto, Result<bool>>(command);

    [RequirePermission(Permissions.ForceRiskDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteForceRiskDto, Result<bool>>(new DeleteForceRiskDto(guid, revision));

}
