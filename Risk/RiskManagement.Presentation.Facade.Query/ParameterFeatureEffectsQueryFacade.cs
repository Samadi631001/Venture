using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ParameterFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ParameterFeatureEffects;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ParameterFeatureEffectsQueryFacade(IQueryBusAsync queryBusAsync) : IParameterFeatureEffectsQueryFacade
{
    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    public Task<Result<List<ParameterFeatureEffectsListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ParameterFeatureEffectsListDto>>>();

    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    public Task<Result<ParameterFeatureEffectsDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ParameterFeatureEffectsDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    public Task<Result<List<ParameterFeatureEffectsComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ParameterFeatureEffectsComboDto>>>();

}
