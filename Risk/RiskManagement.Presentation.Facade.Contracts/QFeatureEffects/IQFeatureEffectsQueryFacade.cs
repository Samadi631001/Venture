using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.QFeatureEffects;
namespace RiskManagement.Presentation.Facade.Contracts.QFeatureEffects;
public interface IQFeatureEffectsQueryFacade
{
    Task<Result<List<QFeatureEffectsListDto>>> List();
    Task<Result<QFeatureEffectsDetailDto>> GetDetails(Guid guid);
    Task<Result<List<QFeatureEffectsComboDto>>> GetForCombo();
}
