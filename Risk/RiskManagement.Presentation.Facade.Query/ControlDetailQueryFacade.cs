using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ControlDetail;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ControlDetailQueryFacade(IQueryBusAsync queryBusAsync) : IControlDetailQueryFacade
{
    [RequirePermission(Permissions.ControlDetailRead)]
    public async Task<Result<List<ControlDetailListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ControlDetailListDto>>>();

    [RequirePermission(Permissions.ControlDetailRead)]
    public async Task<Result<ControlDetailDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ControlDetailDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ControlDetailRead)]
    public async Task<Result<List<ControlDetailComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ControlDetailComboDto>>>();
}
