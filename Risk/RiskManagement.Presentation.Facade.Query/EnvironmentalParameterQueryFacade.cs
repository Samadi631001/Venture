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
    public async Task<Result<List<EnvironmentalParameterListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalParameterListDto>>>();

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    public async Task<Result<EnvironmentalParameterDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalParameterDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    public async Task<Result<List<EnvironmentalParameterComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalParameterComboDto>>>();
}
