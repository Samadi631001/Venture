using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class InternalRiskTypeQueryFacade(IQueryBusAsync queryBusAsync) : IInternalRiskTypeQueryFacade
{
    [RequirePermission(Permissions.InternalRiskTypeRead)]
    public async Task<Result<List<InternalRiskTypeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<InternalRiskTypeListDto>>>();

    [RequirePermission(Permissions.InternalRiskTypeRead)]
    public async Task<Result<InternalRiskTypeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<InternalRiskTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.InternalRiskTypeRead)]
    public async Task<Result<List<InternalRiskTypeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<InternalRiskTypeComboDto>>>();
}
