using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessStep;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessStep;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ProcessStepQueryFacade(IQueryBusAsync queryBusAsync) : IProcessStepQueryFacade
{
    [RequirePermission(Permissions.ProcessStepRead)]
    public async Task<Result<List<ProcessStepListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ProcessStepListDto>>>();

    [RequirePermission(Permissions.ProcessStepRead)]
    public async Task<Result<ProcessStepDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ProcessStepDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ProcessStepRead)]
    public async Task<Result<List<ProcessStepComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ProcessStepComboDto>>>();
}
