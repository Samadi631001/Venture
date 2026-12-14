using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Strategy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Strategy;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class StrategyCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IStrategyCommandFacade
{
    [RequirePermission(Permissions.StrategyWrite)]
    public Task<Result<Guid>> Create(CreateStrategyDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateStrategyDto, Result<Guid>>(command);

    [RequirePermission(Permissions.StrategyWrite)]
    public Task<Result<bool>> Edit(EditStrategyDto command) =>
        responsiveCommandBusAsync.Dispatch<EditStrategyDto, Result<bool>>(command);

    [RequirePermission(Permissions.StrategyDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteStrategyDto, Result<bool>>(new DeleteStrategyDto(guid, revision));

}
