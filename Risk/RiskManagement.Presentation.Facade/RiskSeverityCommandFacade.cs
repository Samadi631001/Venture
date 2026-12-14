using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskSeverity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskSeverityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskSeverityCommandFacade
{
    [RequirePermission(Permissions.RiskSeverityWrite)]
    public Task<Result<Guid>> Create(CreateRiskSeverityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskSeverityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskSeverityWrite)]
    public Task<Result<bool>> Edit(EditRiskSeverityDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskSeverityDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskSeverityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskSeverityDto, Result<bool>>(new DeleteRiskSeverityDto { Guid = guid, Revision = revision });

}
