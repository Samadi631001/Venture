using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskIdentificationQueryFacade(IQueryBusAsync queryBusAsync) : IRiskIdentificationQueryFacade
{
    [RequirePermission(Permissions.RiskIdentificationRead)]
    public Task<Result<List<RiskIdentificationListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskIdentificationListDto>>>();

    [RequirePermission(Permissions.RiskIdentificationRead)]
    public Task<Result<RiskIdentificationDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskIdentificationDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskIdentificationRead)]
    public Task<Result<List<RiskIdentificationComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskIdentificationComboDto>>>();

}
