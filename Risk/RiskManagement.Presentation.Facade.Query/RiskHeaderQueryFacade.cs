using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskHeader;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskHeaderQueryFacade(IQueryBusAsync queryBusAsync) : IRiskHeaderQueryFacade
{
    [RequirePermission(Permissions.RiskHeaderRead)]
    public async Task<Result<List<RiskHeaderListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskHeaderListDto>>>();

    [RequirePermission(Permissions.RiskHeaderRead)]
    public async Task<Result<RiskHeaderDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskHeaderDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskHeaderRead)]
    public async Task<Result<List<RiskHeaderComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskHeaderComboDto>>>();
}
