using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ProcessPeriodQueryFacade(IQueryBusAsync queryBusAsync) : IProcessPeriodQueryFacade
{
    [RequirePermission(Permissions.ProcessPeriodRead)]
    public Task<Result<List<ProcessPeriodListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ProcessPeriodListDto>>>();

    [RequirePermission(Permissions.ProcessPeriodRead)]
    public Task<Result<ProcessPeriodDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ProcessPeriodDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ProcessPeriodRead)]
    public Task<Result<List<ProcessPeriodComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ProcessPeriodComboDto>>>();

}
