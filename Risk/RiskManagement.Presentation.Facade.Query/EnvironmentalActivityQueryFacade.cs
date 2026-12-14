using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalActivityQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalActivityQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    public Task<Result<List<EnvironmentalActivityListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalActivityListDto>>>();

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    public Task<Result<EnvironmentalActivityDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalActivityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    public Task<Result<List<EnvironmentalActivityComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalActivityComboDto>>>();

}
