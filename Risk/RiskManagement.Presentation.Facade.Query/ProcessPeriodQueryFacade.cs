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
    public async Task<Result<List<ProcessPeriodListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ProcessPeriodListDto>>>();

    [RequirePermission(Permissions.ProcessPeriodRead)]
    public async Task<Result<ProcessPeriodDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ProcessPeriodDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ProcessPeriodRead)]
    public async Task<Result<List<ProcessPeriodComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ProcessPeriodComboDto>>>();
}
