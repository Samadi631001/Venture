using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalEffectQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalEffectQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    public async Task<Result<List<EnvironmentalEffectListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalEffectListDto>>>();

    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    public async Task<Result<EnvironmentalEffectDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalEffectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    public async Task<Result<List<EnvironmentalEffectComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalEffectComboDto>>>();
}
