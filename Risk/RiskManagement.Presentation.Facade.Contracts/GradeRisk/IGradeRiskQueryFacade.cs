using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
namespace RiskManagement.Presentation.Facade.Contracts.GradeRisk;
public interface IGradeRiskQueryFacade
{
    Task<Result<List<GradeRiskListDto>>> List();
    Task<Result<GradeRiskDetailDto>> GetDetails(Guid guid);
    Task<Result<List<GradeRiskComboDto>>> GetForCombo();

    Task<Result<List<GradeRiskMatrixDto>>> GetMatrix();
}
