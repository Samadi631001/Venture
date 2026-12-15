using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Urgency;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Urgency;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class UrgencyQueryFacade(IQueryBusAsync queryBusAsync) : IUrgencyQueryFacade
{
    [RequirePermission(Permissions.UrgencyRead)]
    public async Task<Result<List<UrgencyListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<UrgencyListDto>>>();

    [RequirePermission(Permissions.UrgencyRead)]
    public async Task<Result<UrgencyDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<UrgencyDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.UrgencyRead)]
    public async Task<Result<List<UrgencyComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<UrgencyComboDto>>>();
}
