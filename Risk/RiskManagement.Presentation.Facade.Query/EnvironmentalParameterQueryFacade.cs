using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalParameterQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalParameterQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    public Task<Result<List<EnvironmentalParameterListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalParameterListDto>>>();

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    public Task<Result<EnvironmentalParameterDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalParameterDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    public Task<Result<List<EnvironmentalParameterComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalParameterComboDto>>>();

}
