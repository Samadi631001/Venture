using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskGrade;
namespace RiskManagement.Presentation.Facade.Contracts.RiskGrade;
public interface IRiskGradeQueryFacade
{
    Task<Result<List<RiskGradeListDto>>> List();
    Task<Result<RiskGradeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskGradeComboDto>>> GetForCombo();

    Task<Result<List<RiskGradeMatrixDto>>> GetMatrix();
}
