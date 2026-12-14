using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskDetail;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskDetailCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskDetailCommandFacade
{
    [RequirePermission(Permissions.RiskDetailWrite)]
    public Task<Result<Guid>> Create(CreateRiskDetailDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskDetailDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskDetailWrite)]
    public Task<Result<bool>> Edit(EditRiskDetailDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskDetailDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskDetailDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskDetailDto, Result<bool>>(new DeleteRiskDetailDto { Guid = guid, Revision = revision });

}
