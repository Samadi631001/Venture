using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffectsList;
namespace RiskManagement.Presentation.Facade.Contracts.EnvEffectsList;
public interface IEnvEffectsListQueryFacade
{
    Task<Result<List<EnvEffectsListListDto>>> List();
    Task<Result<EnvEffectsListDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvEffectsListComboDto>>> GetForCombo();
}
