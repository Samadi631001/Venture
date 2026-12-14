using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
namespace RiskManagement.Presentation.Facade.Contracts.DominoAffect;
public interface IDominoAffectQueryFacade
{
    Task<Result<List<DominoAffectListDto>>> List();
    Task<Result<DominoAffectDetailDto>> GetDetails(Guid guid);
    Task<Result<List<DominoAffectComboDto>>> GetForCombo();
}
