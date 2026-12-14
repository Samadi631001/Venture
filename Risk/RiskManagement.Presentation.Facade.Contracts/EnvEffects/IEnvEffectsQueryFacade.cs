using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
namespace RiskManagement.Presentation.Facade.Contracts.EnvEffects;
public interface IEnvEffectsQueryFacade
{
    Task<Result<List<EnvEffectsListDto>>> List();
    Task<Result<EnvEffectsDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvEffectsComboDto>>> GetForCombo();
}
