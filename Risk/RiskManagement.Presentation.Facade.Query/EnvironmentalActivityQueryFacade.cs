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
    public async Task<Result<List<EnvironmentalActivityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalActivityListDto>>>();

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    public async Task<Result<EnvironmentalActivityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalActivityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    public async Task<Result<List<EnvironmentalActivityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalActivityComboDto>>>();
}
