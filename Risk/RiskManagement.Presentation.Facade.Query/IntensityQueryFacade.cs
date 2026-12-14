using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Intensity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Intensity;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class IntensityQueryFacade(IQueryBusAsync queryBusAsync) : IIntensityQueryFacade
{
    [RequirePermission(Permissions.IntensityRead)]
    public Task<Result<List<IntensityListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<IntensityListDto>>>();

    [RequirePermission(Permissions.IntensityRead)]
    public Task<Result<IntensityDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<IntensityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IntensityRead)]
    public Task<Result<List<IntensityComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<IntensityComboDto>>>();

}
