using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskHeader;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskHeaderCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskHeaderCommandFacade
{
    [RequirePermission(Permissions.RiskHeaderWrite)]
    public Task<Result<Guid>> Create(CreateRiskHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskHeaderDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskHeaderWrite)]
    public Task<Result<bool>> Edit(EditRiskHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskHeaderDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskHeaderDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskHeaderDto, Result<bool>>(new DeleteRiskHeaderDto { Guid = guid, Revision = revision });

}
