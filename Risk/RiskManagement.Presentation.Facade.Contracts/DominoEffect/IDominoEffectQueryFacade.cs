using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoEffect;
namespace RiskManagement.Presentation.Facade.Contracts.DominoEffect;
public interface IDominoEffectQueryFacade
{
    Task<Result<List<DominoEffectListDto>>> List();
    Task<Result<DominoEffectDetailDto>> GetDetails(Guid guid);
    Task<Result<List<DominoEffectComboDto>>> GetForCombo();
}
