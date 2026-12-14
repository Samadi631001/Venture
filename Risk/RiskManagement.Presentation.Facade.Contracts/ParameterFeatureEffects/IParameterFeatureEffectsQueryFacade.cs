using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ParameterFeatureEffects;
namespace RiskManagement.Presentation.Facade.Contracts.ParameterFeatureEffects;
public interface IParameterFeatureEffectsQueryFacade
{
    Task<Result<List<ParameterFeatureEffectsListDto>>> List();
    Task<Result<ParameterFeatureEffectsDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ParameterFeatureEffectsComboDto>>> GetForCombo();
}
