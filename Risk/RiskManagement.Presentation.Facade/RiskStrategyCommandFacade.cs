using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskStrategy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskStrategyCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskStrategyCommandFacade
{
    [RequirePermission(Permissions.RiskStrategyWrite)]
    public Task<Result<Guid>> Create(CreateRiskStrategyDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskStrategyDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskStrategyWrite)]
    public Task<Result<bool>> Edit(EditRiskStrategyDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskStrategyDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskStrategyDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskStrategyDto, Result<bool>>(new DeleteRiskStrategyDto { Guid = guid, Revision = revision });

}
