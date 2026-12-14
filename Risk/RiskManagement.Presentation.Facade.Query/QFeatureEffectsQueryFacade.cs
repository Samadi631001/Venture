using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.QFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.QFeatureEffects;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class QFeatureEffectsQueryFacade(IQueryBusAsync queryBusAsync) : IQFeatureEffectsQueryFacade
{
    [RequirePermission(Permissions.QFeatureEffectsRead)]
    public Task<Result<List<QFeatureEffectsListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<QFeatureEffectsListDto>>>();

    [RequirePermission(Permissions.QFeatureEffectsRead)]
    public Task<Result<QFeatureEffectsDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<QFeatureEffectsDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.QFeatureEffectsRead)]
    public Task<Result<List<QFeatureEffectsComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<QFeatureEffectsComboDto>>>();

}
