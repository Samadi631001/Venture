using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
public interface IEnvironmentalEffectQueryFacade
{
    Task<Result<List<EnvironmentalEffectListDto>>> List();
    Task<Result<EnvironmentalEffectDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalEffectComboDto>>> GetForCombo();
}
